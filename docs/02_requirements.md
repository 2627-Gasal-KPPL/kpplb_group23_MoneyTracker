# Software Requirements Specification (SRS): MoneyTracker CLI

**Nama Proyek:** MoneyTracker CLI  
**Tahap SDLC:** Requirements (Waterfall — Hari 3–4)  
**Penanggung Jawab:** Sulthaan Daffaa' Hadiansyach  
**Target Platform:** Command Line Interface (C# / .NET)

---

## 1. Tujuan dan Ruang Lingkup
**MoneyTracker CLI** adalah aplikasi baris perintah (*Command Line Interface*) yang dirancang untuk membantu mahasiswa dan masyarakat umum mencatat pemasukan serta pengeluaran sehari-hari secara praktis tanpa antarmuka yang rumit. Aplikasi ini berfokus pada pencatatan transaksi, perhitungan saldo otomatis, peninjauan riwayat transaksi, dan penyimpanan data secara lokal agar riwayat keuangan tetap terjaga saat aplikasi ditutup.

---

## 2. Pengguna Target
- **Pengguna Tunggal (Mahasiswa / Individu):** Mengoperasikan aplikasi secara lokal melalui terminal untuk mencatat transaksi harian, mengecek sisa saldo, dan memantau arus kas pribadi tanpa memerlukan akun atau koneksi internet.

---

## 3. Kebutuhan Fungsional (Functional Requirements)

| ID | Fitur | Deskripsi Kebutuhan | Prioritas |
| :--- | :--- | :--- | :--- |
| **FR-01** | **Catat Pemasukan** | Pengguna dapat menambahkan transaksi pemasukan dengan mengisi nominal (angka positif > 0), deskripsi/kategori (misal: Uang Saku, Gaji, Bonus), dan tanggal transaksi (default tanggal hari ini atau input manual). | Must Have |
| **FR-02** | **Catat Pengeluaran** | Pengguna dapat menambahkan transaksi pengeluaran dengan mengisi nominal (angka positif > 0), deskripsi/kategori (misal: Makan, Transportasi, Kos), dan tanggal transaksi. Sistem memberi peringatan jika pengeluaran melebihi saldo saat ini. | Must Have |
| **FR-03** | **Lihat Saldo & Ringkasan** | Pengguna dapat melihat total pemasukan, total pengeluaran, dan saldo bersih (`Total Pemasukan - Total Pengeluaran`) yang terhitung otomatis dari seluruh transaksi tersimpan. | Must Have |
| **FR-04** | **Lihat Riwayat Transaksi** | Pengguna dapat menampilkan daftar seluruh transaksi yang pernah dicatat dalam format tabel CLI yang rapi (memuat ID/nomor, tanggal, jenis transaksi, keterangan, dan nominal). | Must Have |
| **FR-05** | **Filter Riwayat Transaksi** | Pengguna dapat menyaring riwayat transaksi berdasarkan jenis (*Pemasukan* atau *Pengeluaran*) atau bulan tertentu untuk memudahkan pemantauan. | Should Have |
| **FR-06** | **Edit Transaksi** | Pengguna dapat mengubah detail transaksi tertentu berdasarkan ID/nomor urut apabila terjadi kesalahan pencatatan, dan saldo otomatis diperbarui. | Should Have |
| **FR-07** | **Hapus Transaksi** | Pengguna dapat menghapus transaksi tertentu berdasarkan ID/nomor urut apabila terjadi kesalahan pencatatan, dan saldo otomatis diperbarui. | Should Have |
| **FR-08** | **Penyimpanan Data Lokal** | Sistem otomatis memuat data transaksi dari file lokal (misal: `transactions.json` atau `transactions.csv`) saat aplikasi dibuka dan menyimpan perubahan setiap kali ada transaksi baru atau penghapusan. | Must Have |
| **FR-09** | **Menu Navigasi & Keluar** | Aplikasi menampilkan menu utama bernomor secara berulang hingga pengguna memilih opsi keluar. Input menu yang tidak dikenali harus ditolak dengan pesan error yang jelas. | Must Have |

---

## 4. Kebutuhan Non-Fungsional (Non-Functional Requirements)

| ID | Kategori | Deskripsi Kebutuhan |
| :--- | :--- | :--- |
| **NFR-01** | **Usability** | Tampilan teks, instruksi menu, dan format mata uang (Rupiah/IDR) mudah dibaca di terminal. Pesan kesalahan ditulis dengan bahasa yang jelas dan memandu pengguna untuk input ulang. |
| **NFR-02** | **Reliability & Validasi** | Aplikasi tidak boleh *crash* akibat input tidak valid (seperti huruf pada kolom nominal, angka nol/negatif, atau format tanggal salah). File penyimpanan yang belum ada harus dibuat otomatis. |
| **NFR-03** | **Performance** | Proses membaca file lokal, menghitung saldo, dan menampilkan riwayat berlangsung dalam waktu kurang dari 1 detik untuk penggunaan hingga 1.000 data transaksi. |
| **NFR-04** | **Maintainability & Testability** | Logika bisnis (perhitungan saldo, tambah/hapus transaksi, validasi input, dan baca/tulis file) dipisahkan dari tampilan menu CLI sehingga dapat diuji secara otomatis pada proyek `MoneyTracker.Tests/`. |
| **NFR-05** | **Portability** | Aplikasi dapat dikompilasi dan dijalankan di sistem operasi Windows, macOS, maupun Linux yang mendukung .NET SDK/Runtime. |

---

## 5. Batasan Sistem dan Asumsi
1. **Single-User & Offline:** Aplikasi berjalan secara lokal tanpa fitur registrasi, login, atau sinkronisasi *cloud*.
2. **Mata Uang Tunggal:** Seluruh nominal transaksi diasumsikan menggunakan mata uang Rupiah (IDR).
3. **Antarmuka Teks:** Interaksi sepenuhnya dilakukan melalui *keyboard* pada jendela terminal/CLI.

---

## 6. Kriteria Penerimaan Dasar (Acceptance Criteria)
- **AC-01:** Memasukkan pemasukan `Rp500.000` dan pengeluaran `Rp150.000` menghasilkan saldo bersih `Rp350.000`.
- **AC-02:** Memasukkan nominal `0`, `-50000`, atau teks `"abc"` ditolak oleh sistem dengan pesan validasi tanpa menghentikan program.
- **AC-03:** Menutup aplikasi lalu membukanya kembali tetap menampilkan seluruh transaksi dan saldo terakhir yang telah disimpan sebelumnya.
- **AC-04:** Seluruh skenario perhitungan saldo, tambah/hapus transaksi, dan validasi lulus pada pengujian unit di `MoneyTracker.Tests/`.

