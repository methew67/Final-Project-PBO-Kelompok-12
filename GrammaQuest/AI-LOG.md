# AI-LOG: Penggunaan AI pada Proyek GrammaQuest (Kelompok 12)
- **Alat AI:** Claude (Anthropic), lewat antarmuka chat
- **Periode:** 29 November 2026 sampai 8 Desember 2026
- **Prinsip:** kode dan isi dari AI dibaca, dijalankan, dan dipahami sebelum dipakai. Bagian bertanda `[isi]` diisi sendiri oleh Matthew berdasarkan yang benar-benar dilakukan.
- **Yang tidak dibuat AI:** wawancara, persona, dan temuan pengguna (Lampiran 2 proposal) berasal dari wawancara nyata.
- **Catatan tanggal:** tanggal diambil dari riwayat commit dan urutan pengerjaan. Tanda `*` berarti perkiraan, cocokkan dengan `git log`.

## Ringkasan

| No | Tanggal | Tujuan | File/bagian terdampak | Peran AI | Verifikasi oleh Matthew |
|----|---------|--------|-----------------------|----------|--------------------------|
| 1 | 29 Nov 2026 | Membagi tugas Pos M2 ke anggota | Tidak ada file kode (pesan koordinasi ke grup) | Menyusun daftar tugas per anggota, kontrak antarmodul, dan draft pesan | Dicocokkan dengan tabel pembagian tugas di proposal |
| 2 | 29 Nov 2026 | Model, loader, isi materi, dan tampilan awal Learning Mode | `LearningMaterial.cs`, `GrammarTopicLoader.cs`, `GrammarTopics.json`, `LearningForm.cs` | Menulis kode awal dan draft isi 4 materi | Dijalankan (`dotnet run`), keempat materi tampil benar |
| 3 | 29 Nov 2026 | Bantuan Git awal | Tidak ada file kode | Menjelaskan langkah branch, publish, dan Pull Request lewat Source Control VS Code | Dijalankan sendiri, hasil dicek di GitHub |
| 4 | 29 Nov 2026 | Bank soal kuis (120 soal, 30 per materi) | `Content/GrammarQuiz.json` | Menulis draft soal, opsi, kunci jawaban, tingkat kesulitan, dan penjelasan | Struktur divalidasi otomatis (ID unik, kunci ada di opsi); isi soal lihat bagian 13 |
| 5 | 30 Nov 2026* | Ringkasan update untuk presentasi ke dosen dan draft awal AI-LOG | Tidak ada file kode | Menyusun rangkuman bagian Matthew dan template log | Diperiksa agar sesuai kondisi repo |
| 6 | 4 Des 2026 | Menggabungkan kode anggota lain dan memperbaiki masalah Git | `GrammaQuest.csproj`, penghapusan file duplikat `LearningMaterial` | Memandu merge `origin/main`, penyelesaian konflik `.csproj`, dan pembersihan file kembar | Build sukses, daftar Changes bersih, hasil dicek di GitHub |
| 7 | 4 Des 2026 | Menyambungkan bank soal ke materi | `Features/Learning/QuizBankLoader.cs`, `LearningMaterial.cs` | Menulis loader JSON yang mengubah data menjadi `MultipleChoiceQuestion` dan `TrueFalseQuestion`, serta `AttachQuiz()` | Dibuat setelah membaca kode `Question`, `Quiz`, dan `QuizManager` milik Fateh; dites tiap materi menampilkan 30 soal |
| 8 | 4 Des 2026 | Layar kuis | `Features/Learning/QuizForm.cs`, `LearningForm.cs` | Menulis form kuis (umpan balik per soal, skor, evaluasi jawaban) dan pembaruan `LearningForm` | Dikerjakan satu kuis sampai layar hasil; berjalan |
| 9 | 4 Des 2026 | Perencanaan tugas Pos M3 | Tidak ada file kode | Menyusun daftar pekerjaan dan prioritas dari timeline proposal | Dicocokkan dengan tabel timeline dan K1-K7 di proposal |
| 10 | 8 Des 2026 | Memeriksa kecocokan kode Zidan dengan bagian Learning | Tidak ada file kode (membaca diff `MainForm`, `ProgressManager`, `JsonStorage`) | Menganalisis diff dan menyusun skenario tes (progres, penyimpanan, file rusak) | Skenario dijalankan: Learning Mode terbuka, progres naik dan tersimpan, file rusak tidak membuat crash |
| 11 | 8 Des 2026 | Paket rilis pertama (v0.1) | Folder `publish` (tidak masuk Git, ada di `.gitignore`) | Memberi perintah `dotnet publish` dan panduan pengecekan dan pembagian | Paket dijalankan lewat `GrammaQuest.exe` |
| 12 | 8 Des 2026 | Memperbarui deskripsi materi agar sesuai cakupan soal | `Content/GrammarTopics.json` | Menyusun ulang deskripsi, pola, dan contoh (bentuk negatif/tanya, `did/didn't`, `was/were`, preposisi tempat) | [isi: sudah dicocokkan dengan buku teks atau belum] |
| 13 | 8 Des 2026 | Pembaruan AI-LOG ini | `AI-LOG.md` | Menyusun ulang log dengan tanggal dan entri M2 sampai M3 | Diperiksa dan dilengkapi oleh Matthew |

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
- **Verifikasi:** [isi: sumber dan halaman buku teks yang dipakai untuk mengecek]

### 13. Verifikasi isi soal dan materi
- [isi: tanggal dan hasil pencocokan 120 soal dengan buku "English for Nusantara" kelas VII]
- [isi: jumlah dan ID soal yang diperbaiki atau dibuang]
- [isi: apakah sudah divalidasi guru, tanggalnya, dan hasilnya]

## Catatan jujur
- Kode dan soal dari AI sudah disalin ke repo setelah dibaca dan dijalankan, bukan dipakai tanpa dibaca.
- Bagian yang belum diverifikasi ditandai `[isi]` dan harus diperbarui sebelum pengumpulan akhir.
- Penggunaan AI berikutnya (misalnya perbaikan dari temuan uji coba dan Laporan Akhir) akan ditambahkan sebagai entri baru.