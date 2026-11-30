# Modul Persistence & Integration — GrammaQuest (Pos M2)

Dokumentasi teknis untuk lapisan penyimpanan data (*persistence*), pengelolaan progres (*progress management*), dan kerangka antarmuka utama (*home*) pada aplikasi desktop **GrammaQuest** (.NET 8 — Windows Forms).

## Struktur Direktori Modul

```text
GrammaQuest/
├── Abstractions/
│   └── IStorage.cs
├── Infrastructure/
│   ├── JsonStorage.cs
│   └── InMemoryStorage.cs
├── Services/
│   └── ProgressManager.cs
└── Forms/
    └── MainForm.cs
```

## Standar Desain & Konvensi Penamaan

1. **Istilah Domain:**
   * `Material` — merepresentasikan materi pembelajaran pada *Learning Mode*.
   * `Level` — merepresentasikan tingkat kesulitan pada *Challenge Mode* (`Easy`, `Normal`, `Hard`).
   * `LearningMode` / `ChallengeMode` — merepresentasikan dua mode utama aplikasi.
2. **Konvensi Pengenal C#:**
   * `PascalCase` untuk nama kelas, *interface*, *property*, dan *method* publik.
   * `_camelCase` untuk *private field*.
   * `camelCase` untuk parameter dan variabel lokal.
   * Konvensi kontrol Windows Forms (`btnLearningMode`, `btnChallengeMode`, `lblProgressStatus`) pada `MainForm`.
3. **Prinsip OOP yang Diterapkan:**
   * **Abstraksi & Interface:** `ProgressManager` hanya bergantung pada kontrak `IStorage`, terlepas dari detail penyimpanan fisik.
   * **Dependency Injection (DI):** `IStorage` disuntikkan melalui konstruktor `ProgressManager`, dan `ProgressManager` disuntikkan melalui konstruktor `MainForm`.
   * **Enkapsulasi:** Koleksi status progres (`_completedMaterials`, `_unlockedLevels`, `_levelHighScores`) bersifat `private` dan hanya dapat diubah melalui *method* publik yang terkontrol.
   * **Pemisahan Logika & UI:** Aturan kelulusan materi, pembukaan kunci mode, dan pencatatan skor tertinggi dikelola di `ProgressManager`, sedangkan `MainForm` hanya memperbarui tampilan.

## Spesifikasi Teknis per File

### 1. `Abstractions/IStorage.cs`
* **Namespace:** `GrammaQuest.Abstractions`
* **Peran:** Kontrak abstraksi lapisan penyimpanan data mentah berbasis `string`.

| Anggota | Tipe | Deskripsi |
| :--- | :--- | :--- |
| `void Save(string data)` | Method | Menyimpan *string* data ke media penyimpanan. |
| `string Load()` | Method | Membaca dan mengembalikan *string* data dari media penyimpanan. |

### 2. `Infrastructure/JsonStorage.cs`
* **Namespace:** `GrammaQuest.Infrastructure`
* **Implementasi:** `IStorage`, `IDisposable`
* **Peran:** Mengelola pembacaan dan penulisan berkas JSON lokal menggunakan `FileStream`, `StreamReader`, dan `StreamWriter` (UTF-8). Berkas `progres.json` tidak dibuat secara statis di repositori, melainkan dibuat otomatis saat *runtime* ketika `Save()` dijalankan.

| Anggota | Deskripsi |
| :--- | :--- |
| `JsonStorage()` | Konstruktor default; mengarahkan berkas ke `%AppData%\GrammaQuest\progres.json` dan membuat direktori jika belum ada. |
| `JsonStorage(string filePath)` | Konstruktor alternatif untuk menentukan lokasi berkas kustom. |
| `void Save(string data)` | Menulis ulang berkas JSON dan melepas *stream* pada blok `finally`. Melempar `ObjectDisposedException` jika objek sudah di-*dispose*. |
| `string Load()` | Mengembalikan `string.Empty` jika berkas belum ditemukan di disk, atau membaca seluruh isi berkas jika sudah tersedia. |
| `void Dispose()` | Membersihkan `_activeStream` yang masih aktif dan menandai objek sebagai *disposed*. |

### 3. `Infrastructure/InMemoryStorage.cs`
* **Namespace:** `GrammaQuest.Infrastructure`
* **Implementasi:** `IStorage`
* **Peran:** Penyimpanan sementara di memori (RAM) untuk menguji logika `ProgressManager` tanpa menyentuh sistem berkas.

| Anggota | Deskripsi |
| :--- | :--- |
| `void Save(string data)` | Menyimpan `data` ke *field* internal `_storedData` (mengubah `null` menjadi `string.Empty`). |
| `string Load()` | Mengembalikan isi `_storedData`. |

### 4. `Services/ProgressManager.cs`
* **Namespace:** `GrammaQuest.Services`
* **Peran:** Pusat pengelolaan status progres pengguna, aturan pembukaan kunci *Challenge Mode*, dan serialisasi JSON (`System.Text.Json`). Skema internal (`ProgressSnapshot`) menggunakan kunci `string` generik (`materialId` dan `levelName`) yang bersifat sementara hingga format pengenal disepakati bersama tim.

#### Konstruktor
```csharp
public ProgressManager(IStorage storage, int totalMaterials = 4)
```
* Menerima implementasi `IStorage` (melempar `ArgumentNullException` jika `null`) serta jumlah total materi yang wajib diselesaikan (default `4`).
* Secara bawaan menginisialisasi level `"Easy"` dalam status terbuka.

#### Properties Publik

| Property | Tipe | Deskripsi |
| :--- | :--- | :--- |
| `CompletedMaterialsCount` | `int` | Jumlah materi unik yang telah diselesaikan. |
| `TotalMaterialsCount` | `int` | Jumlah total materi yang disyaratkan (`4`). |
| `IsChallengeModeUnlocked` | `bool` | Bernilai `true` apabila `CompletedMaterialsCount >= TotalMaterialsCount`. |
| `HighestUnlockedLevel` | `string` | Mengembalikan level tertinggi yang terbuka (`"Hard"`, `"Normal"`, atau `"Easy"`). |

#### Methods Publik

| Method | Deskripsi |
| :--- | :--- |
| `void UpdateProgress()` | Memicu penyimpanan progres terkini dengan memanggil `SaveProgress()`. |
| `void MarkMaterialCompleted(string materialId)` | Mencatat `materialId` (*case-insensitive*) sebagai selesai dan otomatis menyimpan progres bila terdapat perubahan baru. |
| `void RecordLevelResult(string levelName, int score, string? nextLevelName = null)` | Memperbarui skor tertinggi untuk `levelName` jika `score` melampaui rekor sebelumnya, membuka kunci `nextLevelName` bila disertakan, lalu menyimpan progres. |
| `void SaveProgress()` | Menyerialisasi status progres ke format JSON dan menyimpannya via `_storage.Save(...)`. |
| `void LoadProgress()` | Mereset *state* internal, membaca JSON dari `_storage.Load()`, dan memulihkan progres. Jika berkas JSON rusak (`JsonException`), *state* direset ke kondisi awal sebelum melempar ulang *exception*. |
| `bool IsMaterialCompleted(string materialId)` | Mengecek apakah suatu materi sudah diselesaikan. |
| `bool IsLevelUnlocked(string levelName)` | Mengecek apakah suatu level sudah terbuka. |
| `int GetLevelHighScore(string levelName)` | Mengambil skor tertinggi yang tercatat pada level tertentu (`0` jika belum pernah dimainkan). |
| `string GetProgressSummary()` | Menghasilkan ringkasan teks siap tampil untuk UI (`"Progress: X/4 materials completed \| Unlocked level: <Level>"`). |

### 5. `Forms/MainForm.cs`
* **Namespace:** `GrammaQuest.Forms`
* **Turunan:** `System.Windows.Forms.Form` (`partial class`)
* **Peran:** Kerangka tampilan menu utama (*Home*) yang memanggil `InitializeComponent()` dan mengelola status kunci tombol *Challenge Mode*.

#### Referensi Kontrol UI di `MainForm.cs`
* `btnChallengeMode` — Tombol yang dinonaktifkan (`Enabled = false`) hingga seluruh materi selesai.
* `lblProgressStatus` — Label penampil teks dari `GetProgressSummary()`.
* `btnLearningMode_Click` & `btnChallengeMode_Click` — *Event handler* tombol navigasi yang masih berupa `TODO` menunggu integrasi form modul lain.

#### Method Utama
* `MainForm(ProgressManager progressManager)` — Menerima `ProgressManager`, memanggil `InitializeComponent()`, lalu menjalankan `LoadInitialProgress()`.
* `LoadInitialProgress()` — Memuat data dari penyimpanan saat aplikasi dibuka; menampilkan `MessageBox` peringatan apabila gagal memuat dan melanjutkan dengan progres baru.
* `RefreshUIState()` — Memperbarui properti `Enabled` dan `Text` pada `btnChallengeMode` (`"Challenge Mode"` vs `"Challenge Mode (Locked)"`) serta memperbarui teks `lblProgressStatus`.