# MoneyTracker CLI

Aplikasi baris perintah (*Command Line Interface*) berbasis **C# (.NET 10.0)** untuk membantu mahasiswa dan masyarakat umum mencatat pemasukan serta pengeluaran sehari-hari, memantau riwayat transaksi, dan menghitung saldo keuangan secara sederhana dan praktis.

## Latar Belakang

Mengelola keuangan pribadi merupakan kebiasaan penting, tetapi pencatatan secara manual sering terasa merepotkan. **MoneyTracker CLI** hadir sebagai solusi ringan di terminal agar pengguna dapat mencatat arus kas harian dan memantau kondisi saldo tanpa antarmuka yang rumit.

## Fitur Utama

* **Catat Pemasukan & Pengeluaran:** Menambahkan transaksi baru lengkap dengan nominal, deskripsi, dan tanggal (otomatis menggunakan tanggal hari ini jika dikosongkan).
* **Ringkasan & Saldo Otomatis:** Menghitung total pemasukan, total pengeluaran, dan saldo bersih secara *real-time*.
* **Riwayat Transaksi:** Menampilkan seluruh daftar transaksi secara berurutan dengan format mata uang Rupiah (`Rp`).
* **Filter Transaksi:** Menyaring riwayat transaksi berdasarkan jenis (`income` / `expense`) maupun tahun dan bulan tertentu.
* **Edit & Hapus Transaksi:** Memperbarui detail atau menghapus transaksi berdasarkan ID tanpa mengulang pencatatan dari awal.
* **Penyimpanan Lokal JSON:** Menyimpan dan memuat ulang data transaksi secara otomatis ke file JSON lokal, disertai penanganan aman apabila file rusak.
* **Validasi Input CLI:** Menolak input yang tidak valid (seperti nominal nol/negatif, teks bukan angka, atau format tanggal salah) tanpa membuat aplikasi berhenti mendadak.

## Prasyarat

* [.NET 10.0 SDK](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload) (atau versi runtime yang sesuai)
* Terminal / Command Prompt (Windows, macOS, atau Linux)

## Cara Menjalankan

1. **Clone Repository:**
   ```bash
   git clone https://github.com/2627-Gasal-KPPL/kpplb_group23_MoneyTracker.git
   ```

2. **Masuk ke direktori proyek:**
   ```bash
   cd MoneyTracker
   ```

3. **Jalankan aplikasi utama:**
   ```bash
   dotnet run --project src/MoneyTracker.csproj
   ```

4. **Jalankan pengujian otomatis (18 test cases):**
   ```bash
   dotnet run --project tests/MoneyTracker.Tests
   ```

## Struktur Proyek

```text
MoneyTracker/
├── docs/
│   ├── 01_plan.md
│   ├── 02_requirements.md
│   ├── 03_use_case/
│   │   ├── use_cases.md
│   │   └── use_case_diagram.png
│   ├── 04_design.md
│   └── 05_testing.md
├── src/
│   ├── MoneyTracker.csproj
│   ├── MoneyTracker.cs
│   ├── ConsoleView.cs
│   ├── Program.cs
│   ├── Transaction.cs
│   └── transaction.json
├── tests/
│   └── MoneyTracker.Tests/
│       ├── MoneyTracker.Test.csproj
│       └── Tester.cs
└── README.md
```

## Metode Pengembangan (SDLC)

Proyek ini dikembangkan selama 14 hari menggunakan metode **Waterfall** karena kebutuhan dan ruang lingkup aplikasi sudah terdefinisi dengan jelas sejak awal:

1. **Plan (Hari 1–2):** `01_plan.md`
2. **Requirements (Hari 3–4):** `02_requirements.md`
3. **Use Case (Hari 5–6):** `use_cases.md`, `use_case_diagram.png`
4. **Design (Hari 7–8):** `04_design.md`
5. **Code (Hari 9–11):** `src/Program.cs`
6. **Test (Hari 12–13):** `05_testing.md`, `tests/MoneyTracker.Tests/`
7. **Presentation (Hari 14):** `README.md`, `slides`

## Tim Pengembang

| Anggota | Tugas |
| :--- | :--- |
| **Sulthaan Daffaa' Hadiansyach** | Requirements, Code, Testing, README |
| **Muhammad Fahmi Ilmi** | Use Case, Design, Code, Slides |
