# GrammaQuest – English Grammar Learning

GrammaQuest adalah aplikasi pembelajaran Bahasa Inggris berbasis game yang ditujukan untuk siswa kelas 7 SMP. Aplikasi ini membantu pengguna memahami materi grammar melalui penjelasan materi, kuis latihan, dan permainan bertingkat yang memberikan tantangan secara bertahap.

Aplikasi dikembangkan sebagai **Final Project Pemrograman Berorientasi Objek (PBO) – Kelompok 12** menggunakan C# dan Windows Forms.

## Anggota Kelompok

| No. | Nama | NRP | GitHub |
|---|---|---|---|
| 1 | Matthew Adrian Putra | 5025251252 | [@methew67](https://github.com/methew67) |
| 2 | Ahmad Fateh Eydil Faiq | 5025251234 | [@FatehTula](https://github.com/FatehTula) |
| 3 | Komang Mahatma Langendria | 5025251151 | [@daemon19](https://github.com/daemon19) |
| 4 | Moh. Zidan Ilmi Alwi | 5025251116 | [@Jijidd](https://github.com/Jijidd) |

## Fitur Utama

### 1. Learning Mode

Pengguna dapat mempelajari empat materi grammar Bahasa Inggris. Setiap materi dilengkapi penjelasan singkat, pola atau rumus kalimat, dan contoh penggunaan.

Materi yang tersedia:
1. **Simple Present Tense** – penggunaan untuk kebiasaan, fakta, dan kegiatan rutin.
2. **Past Tense** – penggunaan untuk menyatakan kejadian atau aktivitas yang terjadi di masa lalu.
3. **Preposition** – kata depan untuk menunjukkan hubungan tempat, waktu, atau posisi.
4. **Sentence Connection** – penggunaan kata penghubung untuk menghubungkan kata, frasa, atau kalimat.

### 2. Quiz per Materi

Setiap materi memiliki kuis tersendiri untuk menguji pemahaman pengguna.

- Terdapat 30 soal pada setiap materi.
- Soal terdiri dari pilihan ganda dan benar/salah.
- Pengguna memperoleh umpan balik setelah menjawab, termasuk jawaban yang benar dan penjelasan.
- Pengguna harus memperoleh nilai minimal **70%** untuk menyelesaikan kuis materi.
- Penyelesaian seluruh empat materi dan kuis akan membuka Challenge Mode.

### 3. Challenge Mode

Challenge Mode merupakan permainan utama yang menguji pemahaman pengguna terhadap materi grammar yang telah dipelajari.

Terdapat tiga level:
- **Easy**
- **Normal**
- **Hard**

Setiap level berisi 10 soal dan memiliki batas kelulusan 7 dari 10 soal. Pengguna harus menyelesaikan level secara berurutan untuk membuka level berikutnya. Skor tertinggi setiap level juga ditampilkan.

### 4. Progress dan Penyimpanan

GrammaQuest menyimpan perkembangan belajar pengguna, meliputi:
- Materi yang telah diselesaikan.
- Level Challenge Mode yang telah terbuka.
- Skor tertinggi pada setiap level.

Data progres disimpan secara lokal dalam format JSON pada folder Application Data pengguna, sehingga progres tetap tersedia ketika aplikasi dibuka kembali.

## Tampilan Aplikasi

### Main Menu

Halaman utama menyediakan akses ke Learning Mode, Challenge Mode, petunjuk penggunaan, dan informasi progres pengguna.

<img width="1903" height="1200" alt="image" src="https://github.com/user-attachments/assets/4c792f3f-197b-434b-bed0-8be6274eb9c6" />


### Learning Mode

Pengguna dapat memilih salah satu dari empat materi dan membaca penjelasan, pola kalimat, serta contoh penggunaannya.

<img width="1102" height="688" alt="image" src="https://github.com/user-attachments/assets/2beb14a2-8c2b-490b-8e14-e3a6c025939c" />

### How to Play

Petunjuk penggunaan menjelaskan tahapan belajar, syarat penyelesaian kuis, dan mekanisme pembukaan level.

<img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/a0b45fe6-ab8e-402d-94bf-4c1d0d64468b" />

### Quiz

Kuis menampilkan soal, pilihan jawaban, skor sementara, serta umpan balik dan pembahasan setelah pengguna menjawab.

<img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/54500cd2-4d80-41f2-86e1-06d50ebeb4c2" />

### Challenge Mode

Halaman Challenge Mode menampilkan tiga level permainan beserta status level, batas kelulusan, dan skor tertinggi.

<img width="1912" height="1132" alt="image" src="https://github.com/user-attachments/assets/aafed327-cb64-4520-95a1-eb2be6328439" />

<img width="1600" height="950" alt="image" src="https://github.com/user-attachments/assets/c7562d4f-f495-4c7b-b0c6-466eb6fb5898" />


## Teknologi yang Digunakan

- **Bahasa pemrograman:** C#
- **Framework:** .NET 8
- **GUI:** Windows Forms
- **Penyimpanan konten:** JSON
- **Penyimpanan progres:** JSON lokal
- **IDE yang dapat digunakan:** Visual Studio atau Visual Studio Code dengan .NET SDK

## Struktur Direktori

```text
GrammaQuest/
├── Abstractions/
│   └── IStorage.cs
├── Content/
│   ├── ChallengeLevels.json
│   ├── GrammarQuiz.json
│   └── GrammarTopics.json
├── Domain/
│   ├── Questions/
│   │   ├── InvalidQuestionException.cs
│   │   ├── MultipleChoiceQuestion.cs
│   │   ├── Question.cs
│   │   └── TrueFalseQuestion.cs
│   ├── QuestionResult.cs
│   ├── Quiz.cs
│   └── QuizResult.cs
├── Features/
│   ├── Challenge/
│   │   ├── ChallengeContentLoader.cs
│   │   ├── EasyLevel.cs
│   │   ├── GameForm.cs
│   │   ├── GameForm.Designer.cs
│   │   ├── GameLevel.cs
│   │   ├── HardLevel.cs
│   │   ├── LevelManager.cs
│   │   └── NormalLevel.cs
│   └── Learning/
│       ├── GrammarTopicLoader.cs
│       ├── LearningForm.cs
│       ├── LearningMaterical.cs
│       ├── QuizBankLoader.cs
│       └── QuizForm.cs
├── Forms/
│   ├── MainForm.cs
│   └── MainForm.Designer.cs
├── Infrastructure/
│   ├── InMemoryStorage.cs
│   ├── JsonStorage.cs
│   └── ProgressStorageException.cs
├── Services/
│   ├── ProgressManager.cs
│   ├── QuizCompletedEventArgs.cs
│   ├── QuizManager.cs
│   └── ScoreManager.cs
├── Program.cs
└── GrammaQuest.csproj
```

Folder `docs/images/` pada root repository berisi screenshot aplikasi yang digunakan pada README ini.

## Cara Menjalankan Aplikasi

### Persyaratan

- Sistem operasi Windows.
- .NET 8 SDK atau versi yang mendukung target `net8.0-windows`.
- Dukungan Windows Forms.

### Langkah menjalankan

1. Clone repository:

   ```bash
   git clone https://github.com/methew67/Final-Project-PBO-Kelompok-12.git
   ```

2. Masuk ke direktori proyek:

   ```bash
   cd Final-Project-PBO-Kelompok-12/GrammaQuest
   ```

3. Jalankan aplikasi:

   ```bash
   dotnet run
   ```

Alternatifnya, buka file `GrammaQuest.csproj` melalui Visual Studio, kemudian jalankan proyek menggunakan tombol **Start**.

## Alur Penggunaan

1. Buka aplikasi GrammaQuest.
2. Pilih **Learning Mode**.
3. Pelajari keempat materi grammar yang tersedia.
4. Kerjakan kuis pada setiap materi dan capai nilai minimal 70%.
5. Setelah seluruh materi dan kuis diselesaikan, **Challenge Mode** akan terbuka.
6. Kerjakan level Easy untuk membuka Normal.
7. Selesaikan level Normal untuk membuka Hard.
8. Lihat skor tertinggi dan progres yang tersimpan pada aplikasi.

## Repository

Source code proyek dapat diakses melalui:

[Final-Project-PBO-Kelompok-12 – GitHub](https://github.com/methew67/Final-Project-PBO-Kelompok-12)

---

**GrammaQuest – Learn Grammar Through Learning and Challenges.**
