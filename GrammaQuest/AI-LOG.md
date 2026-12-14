# AI-LOG: Penggunaan AI pada Proyek GrammaQuest (Kelompok 12)

Catatan ini mencatat penggunaan AI oleh **Matthew Adrian Putra (5025251252)** untuk bagian **Learning Mode** (`Features/Learning/*`, `Content/GrammarTopics.json`, `Content/GrammarQuiz.json`) selama Pos M2 sampai Pos M3. Anggota lain mencatat penggunaan AI mereka sendiri.

- **Alat AI:** Claude (Anthropic), lewat antarmuka chat
- **Periode:** 29 November 2026 sampai 13 Desember 2026
- **Prinsip:** kode dan isi dari AI dibaca, dijalankan, dan dipahami sebelum dipakai. Bagian bertanda `[isi]` diisi sendiri oleh Matthew berdasarkan yang benar-benar dilakukan.
- **Yang tidak dibuat AI:** wawancara, persona, dan temuan pengguna (Lampiran 2 proposal) berasal dari wawancara nyata.
- **Catatan tanggal:** tanggal diambil dari riwayat commit dan urutan pengerjaan. Tanda `*` berarti perkiraan, cocokkan dengan `git log`.
- **Cakupan:** log ini hanya mencatat penggunaan AI yang dilakukan lewat percakapan ini. Penggunaan AI lain (jika ada) harus ditambahkan sendiri.

## Ringkasan

| No | Tanggal | Tujuan | File/bagian terdampak | Peran AI | Verifikasi oleh Matthew |
|----|---------|--------|-----------------------|----------|--------------------------|
| 1 | 29 Nov 2026 | Membagi tugas Pos M2 ke anggota | Tidak ada file kode (pesan koordinasi ke grup) | Menyusun daftar tugas per anggota, kontrak antarmodul, dan draft pesan | Dicocokkan dengan tabel pembagian tugas di proposal |
| 2 | 29 Nov 2026 | Model, loader, isi materi, dan tampilan awal Learning Mode | `LearningMaterial.cs`, `GrammarTopicLoader.cs`, `GrammarTopics.json`, `LearningForm.cs` | Menulis kode awal dan draft isi 4 materi | Dijalankan (`dotnet run`), keempat materi tampil benar |
| 3 | 29 Nov 2026 | Bantuan Git awal | Tidak ada file kode | Menjelaskan langkah branch, publish, dan Pull Request lewat Source Control VS Code | Dijalankan sendiri, hasil dicek di GitHub |
| 4 | 29 Nov 2026 | Bank soal kuis (120 soal, 30 per materi) | `Content/GrammarQuiz.json` | Menulis draft soal, opsi, kunci jawaban, tingkat kesulitan, dan penjelasan | Struktur divalidasi otomatis (ID unik, kunci ada di opsi); isi soal lihat "Status verifikasi" |
| 5 | 30 Nov 2026* | Ringkasan update untuk presentasi ke dosen dan draft awal AI-LOG | Tidak ada file kode | Menyusun rangkuman bagian Matthew dan template log | Diperiksa agar sesuai kondisi repo |
| 6 | 4 Des 2026 | Menggabungkan kode anggota lain dan memperbaiki masalah Git | `GrammaQuest.csproj`, penghapusan file duplikat `LearningMaterial` | Memandu merge `origin/main`, penyelesaian konflik `.csproj`, dan pembersihan file kembar | Build sukses, daftar Changes bersih, hasil dicek di GitHub |
| 7 | 4 Des 2026 | Menyambungkan bank soal ke materi | `Features/Learning/QuizBankLoader.cs`, `LearningMaterial.cs` | Menulis loader JSON yang mengubah data menjadi `MultipleChoiceQuestion` dan `TrueFalseQuestion`, serta `AttachQuiz()` | Dibuat setelah membaca kode `Question`, `Quiz`, dan `QuizManager` milik Fateh; dites tiap materi menampilkan 30 soal |
| 8 | 4 Des 2026 | Layar kuis | `Features/Learning/QuizForm.cs`, `LearningForm.cs` | Menulis form kuis (umpan balik per soal, skor, evaluasi jawaban) dan pembaruan `LearningForm` | Dikerjakan satu kuis sampai layar hasil; berjalan |
| 9 | 4 Des 2026 | Perencanaan tugas Pos M3 | Tidak ada file kode | Menyusun daftar pekerjaan dan prioritas dari timeline proposal | Dicocokkan dengan tabel timeline dan K1-K7 di proposal |
| 10 | 8 Des 2026 | Memeriksa kecocokan kode Zidan dengan bagian Learning | Tidak ada file kode (membaca diff `MainForm`, `ProgressManager`, `JsonStorage`) | Menganalisis diff dan menyusun skenario tes (progres, penyimpanan, file rusak) | Skenario dijalankan: Learning Mode terbuka, progres naik dan tersimpan, file rusak tidak membuat crash |
| 11 | 8 Des 2026 | Paket rilis pertama (v0.1) | Folder `publish` (tidak masuk Git, ada di `.gitignore`) | Memberi perintah `dotnet publish` dan panduan pengecekan dan pembagian | Paket dijalankan lewat `GrammaQuest.exe` |
| 12 | 8 Des 2026 | Memperbarui deskripsi materi agar sesuai cakupan soal | `Content/GrammarTopics.json` | Menyusun ulang deskripsi, pola, dan contoh (bentuk negatif/tanya, `did/didn't`, `was/were`, preposisi tempat) | Ditampilkan di aplikasi; pencocokan dengan buku teks lihat "Status verifikasi" |
| 13 | 8 Des 2026 | Memahami alur penghitungan skor, penyimpanan, dan pemetaan K1-K7 ke bagian Learning | Tidak ada file kode | Menjelaskan alur `CheckAnswer`, `Quiz.EvaluateAnswers`, `QuizManager`, `ProgressManager`, serta batas tanggung jawab tiap anggota | Dicocokkan dengan kode di repo [isi: sudah dibaca ulang] |
| 14 | 8 Des 2026 | Perbaikan awal kotak pola yang terpotong | `LearningForm.cs` (saran perubahan layout) | Menyarankan tinggi kotak pola menyesuaikan isi | Temuan berasal dari pengujian sendiri (screenshot); perbaikan belum tuntas, lihat entri 16 |
| 15 | 8-13 Des 2026* | Pertanyaan tentang sumber isi, abstract class/interface, dan daftar perbaikan | Tidak ada file kode | Menjelaskan bahwa materi dan soal ditulis AI (belum bersumber dari buku), memetakan abstract class dan interface proyek, dan menyusun daftar perbaikan | Dicocokkan dengan kode di repo [isi: sudah dicek di repo] |
| 16 | 13 Des 2026 | Perbaikan layout Learning Mode: deskripsi dan pola terpotong | `Features/Learning/LearningForm.cs` | Menulis ulang layout agar tinggi judul, deskripsi, dan pola mengikuti isi, dan contoh dapat di-scroll | Ditemukan dari tes ulang (Simple Present dan Past Tense); [isi: hasil tes setelah perbaikan] |
| 17 | 13 Des 2026 | Pembaruan AI-LOG ini | `AI-LOG.md` | Menambahkan entri 13-18 dan merapikan numerasi | Diperiksa dan dilengkapi oleh Matthew |
| 18 | 13 Des 2026 | Mencocokkan materi dengan buku "English for Nusantara" kelas VII dan menyesuaikan materi | Tidak ada kode; `Content/GrammarTopics.json` | Membaca teks buku (daftar isi, Scope and Sequence, bagian Language Focus), membandingkan dengan 4 materi, dan menambah irisan dengan buku pada Preposition dan Sentence Connection | [isi: tanggal Matthew mengecek sendiri halaman buku] |

## Detail

### 1. Pembagian tugas Pos M2 (29 Nov)
- **Prompt (ringkas):** meminta pembagian tugas Pos M2 (K1-K4 dan alur belajar berjalan) sesuai tabel pembagian tugas anggota di proposal.
- **Hasil AI:** daftar kerja per anggota, urutan ketergantungan (Fateh push `Question` dan `Quiz` lebih dulu), kontrak antarmodul, dan aturan Git.
- **Catatan:** nama "Atma" pada tabel dianggap sama dengan Komang (Challenge Mode).

### 2. Model, loader, materi, dan tampilan awal (29 Nov)
- **Hasil AI:** kelas `LearningMaterial` (field private, K1), `GrammarTopicLoader` (membaca JSON dengan `System.Text.Json`), draft `GrammarTopics.json`, dan `LearningForm` berbasis `TableLayoutPanel`.
- **Perubahan dari diagram awal:** `DisplayMaterial()` mengembalikan `string` (di diagram bertipe `void`) dan ditambah properti `Pattern`, agar logika terpisah dari tampilan (K7).
- **Pemahaman:** [isi: tuliskan dengan kata sendiri mengapa field dibuat private dan mengapa loader dipisah dari form]

### 3. Bantuan Git awal (29 Nov)
- Penjelasan membuat branch, publish, Pull Request, dan merge.
- Masalah yang ditemukan: dua branch bernama mirip (typo `learig`) dan satu commit yang belum ter-push.

### 4. Bank soal (29 Nov)
- **Struktur:** per materi 30 soal (25 pilihan ganda, 5 benar/salah), masing-masing 10 easy, 10 normal, 10 hard, dengan penjelasan jawaban dalam bahasa Indonesia.
- **Keterbatasan:** soal ditulis oleh AI berdasarkan cakupan materi, **bukan disalin dari buku teks**. Karena itu kebenaran grammar dan kesesuaian dengan kurikulum harus dicek ulang (buku teks dan guru).

### 5. Ringkasan presentasi (30 Nov*)
- Rangkuman status bagian Learning Mode dan naskah singkat. Tidak ada kode yang dihasilkan.

### 6. Penggabungan kode dan perbaikan Git (4 Des)
- Merge `origin/main` ke branch kerja, penyelesaian konflik `GrammaQuest.csproj` (dua `ItemGroup` dari dua anggota), penghapusan `ItemGroup` yang berganda, dan penghapusan file duplikat `LearningMaterial` yang membuat build gagal (`CS0101`).
- File uji dari branch lain (`Test.txt`, `tssss.txt`) dihapus sebelum merge ke `main`.

### 7. `QuizBankLoader` dan komposisi materi-kuis (4 Des)
- **Hasil AI:** `QuizBankLoader.AttachTo(...)` membaca `GrammarQuiz.json`, membuat `MultipleChoiceQuestion` atau `TrueFalseQuestion` dari data, membungkusnya dalam `Quiz`, lalu memasangnya ke `LearningMaterial` lewat `AttachQuiz()`.
- **Konsep yang dipakai:** komposisi (K2: satu materi memiliki satu `Quiz`), polimorfisme (K3: soal dibuat dan diperiksa lewat tipe induk `Question`), dan `InvalidQuestionException` untuk data soal yang tidak valid (K5).
- **Pemahaman:** [isi: jelaskan alur dari JSON sampai objek `Quiz`, dan mengapa poin tiap soal dibuat 1]

### 8. `QuizForm` (4 Des)
- **Hasil AI:** layar kuis satu soal per layar, umpan balik edukatif per jawaban, skor sementara, layar hasil (skor akhir, batas lulus 70%, evaluasi soal yang salah dengan penjelasan), serta tombol ulangi dan kembali.
- **Pembagian tanggung jawab (K7):** form hanya menerima input dan menampilkan hasil; skor resmi dihitung `Quiz` dan `QuizManager` milik Fateh, yang juga memicu event `QuizCompleted` (K6).
- **Pemahaman:** [isi: jelaskan bagaimana `QuizForm` terhubung ke `QuizManager` dan `ProgressManager`]

### 9. Perencanaan Pos M3 (4 Des)
- Daftar pekerjaan, prioritas, dan koordinasi antaranggota. Tidak ada kode yang dihasilkan.

### 10. Pemeriksaan kecocokan dengan kode Zidan (8 Des)
- AI membaca diff `MainForm`, `ProgressManager`, dan `JsonStorage` untuk memastikan sambungan ke `LearningForm` dan ID kuis (`simple-present-tense`, dst.) cocok, lalu menyusun skenario tes.
- **Catatan:** kode tersebut milik Zidan; AI hanya dipakai untuk membacanya.

### 11. Paket rilis v0.1 (8 Des)
- Perintah `dotnet publish -c Release -r win-x64 --self-contained true -o ..\publish`, pengecekan isi folder `Content`, dan cara membagikan paket ke penguji. Folder `publish` ditambahkan ke `.gitignore`.

### 12. Pembaruan deskripsi materi (8 Des)
- Deskripsi disesuaikan dengan isi 120 soal supaya siswa tidak menemui soal yang tidak dijelaskan di materinya:
  - Simple Present: bentuk negatif/tanya (`do/does`) dan aturan `-es`, `y → ies`.
  - Past Tense: `did/didn't + V1`, `was/were`, dan `y → ied`.
  - Preposition: `at/on/in` untuk waktu, tanggal, dan tempat, serta `under`, `between`, `next to`, `in front of`.
  - Sentence Connection: `and`, `but`, `because`, `so`, dan aturan tidak memakai `because` dan `so` bersamaan.
- **Verifikasi:** lihat "Status verifikasi" di bawah.

### 13. Alur penghitungan skor dan pemetaan K1-K7 (8 Des)
- **Isi penjelasan AI:**
  - Jawaban dicatat di `QuizForm`, diperiksa oleh `CheckAnswer` (kelas `Question`, milik Fateh), lalu dihitung resmi oleh `Quiz.EvaluateAnswers` dan `QuizManager.CompleteQuiz`.
  - Progres (materi selesai, level terbuka) tersimpan di `progres.json` lewat `ProgressManager` dan `JsonStorage` (milik Zidan).
  - Skor dan jumlah benar/salah per kuis tidak disimpan permanen; hanya tampil di layar hasil.
- **Pemetaan K1-K7 ke bagian Learning:** K1 (`LearningMaterial`), K2 (komposisi materi-`Quiz`), K3 (`QuizBankLoader` dan pemanggilan `CheckAnswer`), K4 (DI `QuizManager` lewat constructor), K5 (exception di loader dan constructor berantai `this()` di `LearningForm`), K6 (event `QuizCompleted` dipicu `QuizManager` dan ditangkap `ProgressManager`), K7 (form hanya menampilkan).
- **Keterbatasan yang diakui:** `QuizForm` memakai `switch` tipe soal di `BuildOptions` (bukan polimorfisme murni), batas lulus 70% ditulis di `QuizForm` dan `ProgressManager`, dan event `LearningForm.QuizRequested` belum punya pelanggan.
- **Pemahaman:** [isi: jelaskan alur penghitungan skor dengan kata sendiri]

### 14. Perbaikan awal kotak pola (8 Des)
- **Temuan (pengujian sendiri):** pola kalimat Simple Present dan Past Tense terpotong di kotak pola.
- **Saran AI:** ubah tinggi kotak pola menjadi menyesuaikan isi (`AutoSize`). Perbaikan ini belum menuntaskan masalah, karena deskripsi juga ikut terpotong (lihat entri 16).

### 15. Sumber isi, abstract class/interface, dan daftar perbaikan (8-13 Des*)
- **Sumber isi:** AI menegaskan bahwa materi dan 120 soal ditulis oleh AI, tidak disalin dari buku. Kesesuaian dengan buku "English for Nusantara" kelas VII dan validasi guru masih menjadi tugas Matthew.
- **Abstract class dan interface proyek:** `Question` (abstract, Fateh), `IStorage` (interface, Zidan), dan `GameLevel` (abstract, Komang). Bagian Learning hanya memakai abstraksi tersebut.
- **Daftar perbaikan:** pembaruan deskripsi, `AI-LOG.md`, validasi isi, tampilan 1366×768, dan koordinasi Challenge Mode.

### 16. Perbaikan layout Learning Mode (13 Des)
- **Temuan (tes ulang):** pola kalimat 3 baris terpotong pada Simple Present dan Past Tense, dan deskripsi Past Tense terpotong (bagian "were (we, you, they)" tidak terlihat).
- **Penyebab:** tinggi kotak ditetapkan dengan persentase tetap, bukan mengikuti panjang teks.
- **Perbaikan:** `LearningForm.cs` ditulis ulang; judul, deskripsi, pola, dan tombol memakai tinggi `AutoSize`, teks dibungkus sesuai lebar jendela, dan area contoh dapat di-scroll.
- **Hasil tes setelah perbaikan:** [isi: keempat materi tampil penuh atau belum]

### 17. Pembaruan AI-LOG (13 Des)
- Menambahkan entri 13-18, memperbarui periode, dan merapikan numerasi.

### 18. Pencocokan materi dengan buku teks (13 Des)
- **Yang dilakukan AI:** membaca teks buku "English for Nusantara" untuk SMP/MTs Kelas VII (Kemendikbudristek, 2022) lewat pencarian teks, terutama daftar isi, "Scope and Sequence" (hlm. xvi-xxxi), dan bagian "Language Focus". Pencarian berbasis teks, jadi bagian yang terlewat mungkin ada.
- **Temuan:**
  - Preposition: sesuai (Chapter 0: in/on untuk tanggal; Chapter 3: in, on, under, next to, behind, in front of, above; Chapter 4: at untuk jam; Chapter 5: beside, between, behind, in front of, across from).
  - Simple Present: sesuai sebagian (kegiatan rutin dengan waktu dan tempat, bentuk verb mengikuti subjek, pertanyaan do/does dalam dialog). Aturan -es dan y → ies tidak dijelaskan eksplisit, hanya muncul lewat contoh kata.
  - Past Tense: tidak terdapat di buku ini (kata "past" hanya muncul pada "half past three").
  - Sentence Connection: berbeda cakupan. "Conjunction" di buku berarti penanda urutan (first, second, next, then, finally); and/but/because/so tidak diajarkan sebagai poin materi.
- **Tindak lanjut:** `GrammarTopics.json` ditambah `above`, `beside`, `across from` (Preposition) serta `first, then, next, finally` (Sentence Connection). Isi 120 soal tidak diubah.
- **Pemahaman:** [isi: tuliskan alasan Past Tense dipertahankan walau tidak ada di buku, misalnya kebutuhan narasumber N1]

## Status verifikasi isi soal dan materi (belum selesai)
- **Pencocokan dengan buku "English for Nusantara" kelas VII:** hasil pembacaan teks buku ada di entri 18. Ringkasnya: Preposition sesuai, Simple Present sesuai sebagian, Past Tense tidak ada di buku (ditambahkan atas kebutuhan narasumber N1, disusun dengan bantuan AI), dan Sentence Connection (and, but, because, so) berbeda dengan "conjunction" di buku (first, second, next, then, finally).
- [isi: tanggal Matthew membuka buku sendiri dan halaman yang dipakai untuk mengecek]
- [isi: ID soal yang diperbaiki atau dibuang, termasuk soal yang ambigu]
- [isi: apakah sudah divalidasi guru, tanggalnya, dan hasilnya]

## Catatan jujur
- Kode dan soal dari AI sudah disalin ke repo setelah dibaca dan dijalankan, bukan dipakai tanpa dibaca.
- Bagian yang belum diverifikasi ditandai `[isi]` dan harus diperbarui sebelum pengumpulan akhir.
- Penggunaan AI berikutnya (misalnya perbaikan dari temuan uji coba dan Laporan Akhir) akan ditambahkan sebagai entri baru.


## Penggunaan AI oleh Ahmad Fateh Eydil Faiq (5025251234) — Core Domain dan Assessment Engine

- **Alat AI:** ChatGPT (OpenAI)
- **Cakupan:** `Domain/Questions/*`, `Domain/Quiz.cs`, `QuizResult.cs`, `QuestionResult.cs`, `Services/QuizManager.cs`, `ScoreManager.cs`, dan `QuizCompletedEventArgs.cs`.

| No | Tanggal | Tujuan | File/bagian terdampak | Peran AI | Verifikasi oleh Fateh |
|---|---|---|---|---|---|
| 1 | 2026-11-29 | Merancang struktur Core Domain dan Assessment Engine | `Domain/Questions/*`, `Quiz.cs`, `QuizResult.cs`, `QuestionResult.cs` | Memberikan ide struktur domain, pembagian tanggung jawab setiap class, serta hubungan antarkelas. | Struktur disesuaikan dengan kebutuhan proyek dan dipahami sebelum diterapkan. |
| 2 | 2026-11-29 | Membantu proses debugging dan perbaikan kode | `QuizManager.cs`, `ScoreManager.cs`, `QuizCompletedEventArgs.cs`, serta class domain terkait | Membantu menjelaskan alur kode, menemukan kesalahan, dan memberikan saran perbaikan selama pengembangan. | Kode diperiksa dan diuji kembali untuk memastikan fungsinya berjalan sesuai kebutuhan proyek. |
| 3 | 2026-12-14 | Menambah isi readme | Readme.md | Membuat isi Readme.md  | memberikan file.zip kepada readme agar readme dapat membuat isi dari Readme.md yang sesuai dengan FP GrammaQuest |

### Ringkasan

ChatGPT digunakan sebagai referensi dalam merancang struktur Core Domain dan Assessment Engine, memahami hubungan antarkelas, serta membantu proses debugging dan perbaikan kode GrammaQuest.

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
