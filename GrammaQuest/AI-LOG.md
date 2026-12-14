# AI-LOG: Penggunaan AI pada Proyek GrammaQuest (Kelompok 12)
penggunaan AI oleh **Matthew Adrian Putra (5025251252)** untuk bagian **Learning Mode** (`Features/Learning/*`, `Content/GrammarTopics.json`, `Content/GrammarQuiz.json`). 

- **Alat AI:** Claude (Anthropic), lewat antarmuka chat
- **Prinsip:** kode dan isi dari AI dibaca, dijalankan, dan dipahami sebelum dipakai. Bagian bertanda `[isi]` diisi sendiri oleh Matthew berdasarkan yang benar-benar dilakukan.
- **Yang tidak dibuat AI:** wawancara, persona, dan temuan pengguna (Lampiran 2 proposal) berasal dari wawancara nyata.

## Ringkasan

| No | Tanggal | Tujuan | File/bagian terdampak | Peran AI | Verifikasi oleh Matthew |
|----|---------|--------|-----------------------|----------|--------------------------|
| 1 | [isi] | Membagi tugas Pos M2 ke anggota sesuai tabel pembagian tugas | Tidak ada file kode (pesan koordinasi ke grup) | Menyusun daftar tugas per anggota, kontrak antarmodul (`IStorage`, `Question`, event `QuizCompleted`), dan draft pesan | Dicocokkan dengan tabel pembagian tugas di proposal; disesuaikan dengan kelompok [isi] |
| 2 | [isi] | Membuat model dan loader materi | `Features/Learning/LearningMaterial.cs`, `Features/Learning/GrammarTopicLoader.cs` | Menulis kode awal (field private, property, `DisplayMaterial()`, pembaca JSON) | Dibaca, dijalankan (`dotnet run`), dan dijelaskan ulang [isi] |
| 3 | [isi] | Menulis isi 4 materi grammar | `Content/GrammarTopics.json` | Menyusun draft penjelasan, pola kalimat, dan contoh | Dicocokkan dengan buku teks Bahasa Inggris kelas VII [isi: sudah/belum] |
| 4 | [isi] | Membuat tampilan Learning Mode | `Features/Learning/LearningForm.cs` | Menulis form Windows Forms lewat kode sesuai wireframe (font 14 pt, event `QuizRequested`) | Dijalankan; keempat materi tampil benar, tombol berfungsi |
| 5 | [isi] | Bantuan Git (branch, push, PR, merge) | Tidak ada file kode | Menjelaskan langkah lewat panel Source Control VS Code dan membantu mendiagnosis masalah branch yang belum ter-push | Langkah dijalankan sendiri dan hasilnya dicek di GitHub |
| 6 | [isi] | Membuat bank soal kuis (120 soal, 30 per materi) dengan penjelasan jawaban | `Content/GrammarQuiz.json` | Menulis draft soal, opsi, kunci jawaban, tingkat kesulitan, dan penjelasan | Struktur divalidasi otomatis (ID unik, kunci ada di opsi). Isi soal [isi: sudah/belum] dicocokkan dengan buku teks dan [isi: sudah/belum] divalidasi guru |
| 7 | [isi] | Menyusun ringkasan update untuk presentasi ke dosen | Tidak ada file kode | Menyusun rangkuman bagian Matthew dan naskah singkat | Diperiksa agar sesuai kondisi repo |

## Detail

### 1. Pembagian tugas Pos M2
- **Prompt (ringkas):** meminta pembagian tugas Pos M2 (K1-K4 dan alur belajar berjalan) sesuai tabel pembagian tugas anggota di proposal.
- **Hasil AI:** daftar kerja per anggota, urutan ketergantungan (Fateh push `Question`/`Quiz` lebih dulu), kontrak antarmodul, dan aturan Git.
- **Catatan:** nama "Atma" pada tabel diasumsikan sama dengan Komang (Challenge Mode).

### 2. `LearningMaterial` dan `GrammarTopicLoader`
- **Prompt (ringkas):** meminta file dan isi kode untuk bagian Learning Mode.
- **Hasil AI:** kelas `LearningMaterial` (K1 Enkapsulasi) dan `GrammarTopicLoader` (membaca JSON dengan `System.Text.Json`).
- **Perubahan dari diagram awal:** `DisplayMaterial()` mengembalikan `string` (di diagram bertipe `void`) dan ditambah properti `Pattern`, agar logika tetap terpisah dari tampilan (K7).
- **Pemahaman:** [isi: tuliskan dengan kata sendiri mengapa field dibuat private dan mengapa loader dipisah dari form]

### 3. `GrammarTopics.json`
- **Hasil AI:** draft penjelasan, pola, dan contoh untuk Simple Present, Past Tense, Preposition, dan Sentence Connection.
- **Verifikasi:** [isi: halaman/bab buku teks yang dipakai untuk mencocokkan]

### 4. `LearningForm`
- **Hasil AI:** form Windows Forms yang dibuat lewat kode (`TableLayoutPanel`, `ListBox`, label, dua tombol).
- **Catatan:** pesan `MessageBox` pada tombol Mulai Kuis bersifat sementara sampai `QuizForm` tersambung.
- **Pemahaman:** [isi: jelaskan alur dari memilih materi sampai event `QuizRequested`]

### 5. Bank soal (`GrammarQuiz.json`)
- **Struktur:** per materi 30 soal (25 pilihan ganda, 5 benar/salah), masing-masing 10 easy, 10 normal, 10 hard, dengan penjelasan jawaban dalam bahasa Indonesia.
- **Keterbatasan:** soal ditulis oleh AI berdasarkan cakupan materi, **bukan disalin dari buku teks**. Karena itu kebenaran grammar dan kesesuaian dengan kurikulum harus dicek ulang (buku teks dan guru).
- **Tindak lanjut:** [isi: soal yang diubah atau dibuang setelah dicek]

## Catatan jujur
- Kode dan soal dari AI sudah disalin ke repo setelah dibaca dan dijalankan, bukan dipakai tanpa dibaca.
- Bagian yang belum diverifikasi ditandai pada kolom verifikasi dan harus diperbarui sebelum pengumpulan akhir.
- Penggunaan AI berikutnya (misalnya loader soal dan `QuizForm`) akan ditambahkan sebagai entri baru.

---

## Penggunaan AI oleh Komang Mahatma Langendria / Atma (5025251151) — Challenge Mode

- **Alat AI:** Antigravity AI coding assistant
- **Cakupan:** `Features/Challenge/*`, `Content/ChallengeLevels.json`, dan integrasi `btnChallengeMode_Click` di `Forms/MainForm.cs`.

| No | Tanggal | Tujuan | File/bagian terdampak | Peran AI | Verifikasi oleh Atma |
|----|---------|--------|-----------------------|----------|----------------------|
| 1 | 2026-11-08 | Menyusun bank soal Challenge Mode (30 soal: 10 Easy, 10 Normal, 10 Hard) | `Content/ChallengeLevels.json` | Menulis 30 soal grammar kelas 7 SMP (pilihan ganda & benar/salah) beserta pembahasan | Struktur JSON dan kunci jawaban dicek; perlu validasi lanjutan saat uji coba pengguna |
| 2 | 2026-11-08 | Mengimplementasikan domain level, loader, dan pengelola progres level | `GameLevel.cs`, `EasyLevel.cs`, `NormalLevel.cs`, `HardLevel.cs`, `ChallengeContentLoader.cs`, `LevelManager.cs` | Mengimplementasikan enkapsulasi `GameLevel`, polimorfisme `CalculateReward()`, deserialisasi JSON, dan sinkronisasi `ProgressManager` | Kode dibaca dan disesuaikan dengan kontrak `QuizManager` & `ProgressManager` |
| 3 | 2026-11-08 | Mengimplementasikan tampilan Challenge Mode dan integrasi ke menu utama | `GameForm.Designer.cs`, `GameForm.cs`, `Forms/MainForm.cs` | Membuat 3 tampilan (`pnlLevelSelect`, `pnlGameplay`, `pnlResult`) serta menghubungkan `btnChallengeMode_Click` | Perlu build & uji jalan lengkap di Windows Forms (`dotnet build` / `dotnet run`) |
| 4 | 2026-12-14 | Menyelaraskan soal Challenge Mode dengan buku materi kelas VII dan materi Learning Mode | `Content/ChallengeLevels.json` | Mengaudit 30 soal terhadap `Bahasa-Inggris-BS-KLS-VII.md` dan `GrammarTopics.json`/`GrammarQuiz.json`, lalu mengganti soal `CHL-H-06`, `CHL-H-07` (opsi), `CHL-H-08`, dan `CHL-H-09` agar hanya menguji materi yang ada di Learning Mode & konteks buku | Validasi struktur JSON (`Easy`/`Normal`/`Hard` masing-masing 10 soal) dan `dotnet build GrammaQuest.csproj` berhasil tanpa error |


---

## Penggunaan AI oleh Moh Zidan Ilmi Alwi / Zidan (5025251116) — Persistence of Progress and Integration

- **Alat AI:** Gemini 
- **Cakupan:** `MainForm.Designer.cs`, `JsonStorage.cs`

| No | Tanggal | Tujuan | File/bagian terdampak | Peran AI | Verifikasi oleh Zidan |
|----|---------|--------|-----------------------|----------|-----------------------|
| 1 | 2026-11-29 | Merancang desain tampilan awal untuk main form | `Forms/MainForm.Designer.cs` | Menulis skeleton dan mencari cara yang diperlukan untuk membuat tampilan yang diinginkan | Tampilan form sudah sesuai keinginan |
| 2 | 2026-11-29 | Mencari tahu cara mengakses file json serta melakukan write/read | `Infrastructure/JsonStorage.cs` di method `Save()` dan `Load()` | Menulis kode untuk read dan write ke file json | Melakukan testing untuk load dan save |
| 3 | 2026-12-1 | Mencari tahu konsep class subscribe dan mekanismenya | `Services/ProgressStorage` | Memberikan penjelasan dan contoh kode dari kasus ada | Menulis kode sendiri, memverifikasi dengan AI dan testing |