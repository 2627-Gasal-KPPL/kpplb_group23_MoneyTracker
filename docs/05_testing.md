# Dokumen Pengujian (Test Cases): MoneyTracker CLI

**Nama Proyek:** MoneyTracker CLI  
**Tahap SDLC:** Testing (Waterfall — Hari 12–13)  
**Penanggung Jawab:** Sulthaan Daffaa' Hadiansyach  
**Berkas Pengujian:** `tests/MoneyTracker.Tests/Tester.cs`  
**Metode Eksekusi:** Automated Console Test Runner (`dotnet run --project tests/MoneyTracker.Tests`)

## 1. Ringkasan Cakupan Pengujian

Pengujian otomatis mencakup **17 skenario uji (`T01`–`T17`)** yang memverifikasi kebutuhan fungsional **`FR-01`** hingga **`FR-09`** beserta penanganan *edge case* dan input tidak valid.

## 2. Daftar Test Case

| ID | Req | Skenario Uji | Data Input / Kondisi | Hasil yang Diharapkan | Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **T01** | FR-01 | Tambah transaksi pemasukan valid | `type: "income"`, `amount: 500000`, `desc: "Gaji Bulanan"`, `date: 2026-12-10` | `Count` = 1; `Id` = 1; seluruh properti (`Type`, `Amount`, `Description`, `Date`) tersimpan sesuai input. | ☐ |
| **T02** | FR-01 | Normalisasi *casing* tipe dan spasi deskripsi | `type: "  EXPENSE  "`, `amount: 25000`, `desc: "  Makan Siang  "`, `date: 2026-12-11` | `Type` dinormalisasi menjadi `"expense"` dan `Description` menjadi `"Makan Siang"`. | ☐ |
| **T03** | FR-01 | Tanggal default ke hari ini jika dikosongkan | Pemasukan tanpa tanggal; Pengeluaran dengan `default(DateOnly)` | Kedua transaksi otomatis tercatat menggunakan `DateOnly.FromDateTime(DateTime.Today)`. | ☐ |
| **T04** | FR-01 | Tolak deskripsi kosong atau spasi saja *(Edge Case)* | `desc: ""` dan `desc: "   "` pada `AddTransaction` | Melempar `ArgumentException`; `Count` tetap 0. | ☐ |
| **T05** | FR-01 | Tolak nominal nol, negatif, NaN, dan Infinity *(Edge Case)* | `amount`: `0`, `-5000`, `double.NaN`, `double.PositiveInfinity` | Melempar `ArgumentException` untuk semua input tersebut; `Count` tetap 0. | ☐ |
| **T06** | FR-01 | Tolak tipe transaksi tidak valid & jaga urutan ID *(Wrong Input)* | `type: "transfer"` dan `""`, lalu tambah transaksi valid `income` 75000 | Input tidak valid melempar `ArgumentException`; transaksi valid pertama setelahnya tetap mendapat `Id` = 1. | ☐ |
| **T07** | FR-01 | Terima nominal sangat besar & format Rupiah *(Edge Case)* | `amount: 999999999999`, `desc: "Dana Proyek Besar"` | Nominal tersimpan tanpa *overflow*; `ToString()` memuat format `"Rp999.999.999.999"`. | ☐ |
| **T08** | FR-02 | Tampilkan semua transaksi sesuai urutan & format | Daftar awal kosong, lalu tambah `income` 200000 (`2026-12-01`) dan `expense` 30000 (`2026-12-02`) | Awalnya `Count` = 0; setelah ditambah `Count` = 2 berurutan (`Id` 1, 2); `ToString()` memuat `"2026-12-01 \| income \| Uang Saku \| Rp200.000"`. | ☐ |
| **T09** | FR-03 | Hitung total pemasukan, pengeluaran, dan saldo (positif & defisit) | Awal kosong → `income` 300000, `expense` 120000 → `expense` 250000 | Awal semua 0; setelah transaksi ke-2: Income 300000, Expense 120000, Balance 180000; setelah transaksi ke-3: Balance `-70000`. | ☐ |
| **T10** | FR-05 | Filter transaksi berdasarkan tipe (*case-insensitive*) | 1 `income` (400000) dan 2 `expense` (50000, 25000); filter `"income"` & `"EXPENSE"` | `FilterByType("income")` mengembalikan 1 data; `FilterByType("EXPENSE")` mengembalikan 2 data. | ☐ |
| **T11** | FR-05 | Filter transaksi berdasarkan tahun & bulan | Data `2026-12-01`, `2026-12-31`, `2026-11-15`; filter `(2026, 12)`, `(2026, 1)`, `(2026, 13)`, `(2026, 0)` | Bulan 12 mengembalikan 2 data; bulan 1 mengembalikan 0 data; bulan `13` dan `0` melempar `ArgumentException`. | ☐ |
| **T12** | FR-06 | Ubah transaksi dengan ID valid tanpa mengubah ID | Transaksi ID 1 diubah ke `income`, `150000`, `"Refund Tiket"`, `2026-12-06` | `Id` tetap 1; seluruh field (`Type`, `Amount`, `Description`, `Date`) terbarui sesuai input baru. | ☐ |
| **T13** | FR-06 | Tolak ubah transaksi untuk ID/field tidak valid *(Wrong Input)* | `UpdateTransaction` dengan ID `99`, ID `0`, dan `amount: -100` | ID `99` melempar `KeyNotFoundException`; ID `0` & nominal negatif melempar `ArgumentException`; data ID 1 tetap `100000`. | ☐ |
| **T14** | FR-07 | Hapus transaksi berdasarkan ID & jaga ID tetap naik | Tambah ID 1 & 2, hapus ID 1, tambah item baru; coba hapus ID `99` dan `-1` | `Count` = 1; `GetById(1)` = `null`; item baru mendapat `Id` = 3; ID `99` melempar `KeyNotFoundException`; ID `-1` melempar `ArgumentException`. | ☐ |
| **T15** | FR-08 | Simpan transaksi ke JSON dan muat ulang di *instance* baru | `tracker1` simpan `income` 500000 & `expense` 75000 ke file temp JSON, lalu muat ke `tracker2` dan tambah `25000` | `StorageWarning` kosong; `tracker2.Count` = 2; saldo = `425000`; transaksi baru mendapat `Id` = 3. | ☐ |
| **T16** | FR-08 | Pemulihan saat file JSON penyimpanan rusak *(Edge Case)* | File temp berisi `"{ invalid json content !!!"` dimuat ke `MoneyTracker` | Aplikasi tidak *crash*; `Count` = 0 dan `StorageWarning` terisi pesan peringatan. | ☐ |
| **T17** | FR-09 | Validasi loop input CLI (`ConsoleView`) untuk input salah | Simulasi input via `StringReader`: menu (`abc`, `0`, `9`, `4`), tipe (`invalid-type`, `2`), nominal (`-50`, `0`, `45000`), teks (`   `, `Makan Malam`), tanggal (`13-12-2026`, `2026-12-13`), bulan (`2026-13`, `2026/12`, `2026-12`) | Semua input tidak valid ditolak dan meminta ulang hingga menerima nilai valid: `4`, `"expense"`, `45000`, `"Makan Malam"`, `2026-12-13`, dan `(2026, 12)`. | ☐ |
