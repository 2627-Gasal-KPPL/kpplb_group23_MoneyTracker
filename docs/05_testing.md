# Dokumen Pengujian (Test Cases): MoneyTracker CLI

**Nama Proyek:** MoneyTracker CLI
**Tahap SDLC:** Testing (Waterfall — Hari 12–13)
**Penanggung Jawab:** Sulthaan Daffaa' Hadiansyach
**Berkas Pengujian:** `Tests/MoneyTracker.Tests/Tester.cs`
**Metode Eksekusi:** Automated Console Test Runner (`dotnet run --project Tests/MoneyTracker.Tests`)

## 1. Ringkasan Cakupan Pengujian  
Pengujian otomatis mencakup **18 skenario uji (`T01`–`T18`)** yang memverifikasi kebutuhan fungsional **`FR-01`** hingga **`FR-09`**, kriteria penerimaan (`AC-01`–`AC-03`), serta penanganan *edge case* dan input tidak valid. Seluruh skenario uji telah dieksekusi dengan hasil **18/18 PASS (0 Fail)**.

## 2. Daftar Test Case  
| ID | Req | Skenario Uji | Data Input / Kondisi | Hasil yang Diharapkan | Status |
| --- | --- | --- | --- | --- | --- |
| **T01** | FR-01 | Tambah transaksi pemasukan valid | `type: "income"`, `amount: 500000`, `desc: "Gaji Bulanan"`, `date: 2026-12-10` | `Count` = 1; `Id` = 1; seluruh properti (`Type`, `Amount`, `Description`, `Date`) tersimpan sesuai input. | ☑ PASS |
| **T02** | FR-01 | Tanggal default ke hari ini jika dikosongkan atau `default` | `"income"`, `100000`, `"Bonus"` (tanpa tanggal) & `"expense"`, `15000`, `"Kopi"`, `default` | Kedua transaksi otomatis tercatat menggunakan `DateOnly.FromDateTime(DateTime.Today)`. | ☑ PASS |
| **T03** | FR-01 | Tolak deskripsi kosong atau spasi saja *(Edge Case)* | `desc: ""` dan `desc: "   "` pada `AddTransaction("income", 10000, ...)` | Melempar `ArgumentException`; `Count` tetap 0. | ☑ PASS |
| **T04** | FR-01 | Tolak tipe transaksi tidak valid & jaga urutan ID *(Wrong Input)* | `type: "transfer"` dan `""`, lalu tambah transaksi valid `income` `75000` (`"Valid After Error"`) | Input tidak valid melempar `ArgumentException`; transaksi valid pertama setelahnya tetap mendapat `Id` = 1. | ☑ PASS |
| **T05** | FR-01 | Terima nominal sangat besar tanpa *overflow* *(Edge Case)* | `amount: 999999999999`, `desc: "Dana Proyek Besar"` | Nominal tersimpan tanpa *overflow*; `ToString()` memuat format `"Rp999.999.999.999"`. | ☑ PASS |
| **T06** | FR-02 | Tambah transaksi pengeluaran valid & normalisasi *casing*/spasi | `type: "  EXPENSE  "`, `amount: 25000`, `desc: "  Makan Siang  "`, `date: 2026-12-11` | `Type` dinormalisasi menjadi `"expense"` dan `Description` menjadi `"Makan Siang"`. | ☑ PASS |
| **T07** | FR-02 | Tolak nominal nol, negatif, NaN, dan Infinity *(Edge Case)* | `amount`: `0`, `-50000`, `double.NaN`, `double.PositiveInfinity` | Melempar `ArgumentException` untuk semua input tersebut; `Count` tetap 0. | ☑ PASS |
| **T08** | FR-02 | Izinkan pengeluaran melebihi saldo (saldo negatif) *(Edge Case)* | `income` `100000` (`"Uang Saku"`), lalu `expense` `250000` (`"Beli Komponen"`) | `Count` = 2 (transaksi tetap tercatat tanpa error); `GetBalance()` bernilai `-150000`. | ☑ PASS |
| **T09** | FR-03 | Hitung total pemasukan, pengeluaran, dan saldo bersih *(AC-01)* | Awal kosong → `income` `500000` (`"Uang Saku"`) & `expense` `150000` (`"Makan & Transport"`) | Awal semua 0; setelah transaksi ditambahkan: `GetTotalIncome()` = `500000`, `GetTotalExpense()` = `150000`, `GetBalance()` = `350000`. | ☑ PASS |
| **T10** | FR-04 | Tampilkan semua transaksi sesuai urutan & format baris tabel | Awal kosong, lalu tambah `income` `200000` (`2026-12-01`) dan `expense` `30000` (`2026-12-02`) | Awalnya `Count` = 0; setelah ditambah `Count` = 2 berurutan (`Id` 1, 2); `ToString()` memuat `"1 | 2026-12-01 | income | Uang Saku | Rp200.000"`. | ☑ PASS |
| **T11** | FR-05 | Filter transaksi berdasarkan tipe (*income* / *expense*) | 1 `income` (`400000`) dan 2 `expense` (`50000`, `25000`); filter `"income"` & `"EXPENSE"` | `FilterByType("income")` mengembalikan 1 data; `FilterByType("EXPENSE")` mengembalikan 2 data. | ☑ PASS |
| **T12** | FR-05 | Filter transaksi berdasarkan tahun & rentang satu bulan penuh | Data `2026-12-01`, `2026-12-31`, `2026-11-15`; filter `(2026, 12)`, `(2026, 1)`, `(2026, 13)`, `(2026, 0)` | Bulan 12 mengembalikan 2 data; bulan 1 mengembalikan 0 data; bulan `13` dan `0` melempar `ArgumentException`. | ☑ PASS |
| **T13** | FR-06 | Ubah transaksi dengan ID valid tanpa mengubah ID | Transaksi ID 1 diubah ke `"income"`, `150000`, `"Refund Tiket"`, `2026-12-06` | `Id` tetap 1; seluruh field (`Type`, `Amount`, `Description`, `Date`) terbarui sesuai input baru. | ☑ PASS |
| **T14** | FR-06 | Tolak ubah transaksi untuk ID tidak ada, ID tidak valid, atau field salah *(Wrong Input)* | `UpdateTransaction` dengan ID `99`, ID `0`, dan `amount: -100` | ID `99` melempar `KeyNotFoundException`; ID `0` & nominal negatif melempar `ArgumentException`; data ID 1 tetap `100000`. | ☑ PASS |
| **T15** | FR-07 | Hapus transaksi berdasarkan ID & jaga ID tetap naik monoton | Tambah ID 1 & 2, hapus ID 1, tambah item baru; coba hapus ID `99` dan `-1` | `Count` = 1; `GetById(1)` = `null`; item baru mendapat `Id` = 3; ID `99` melempar `KeyNotFoundException`; ID `-1` melempar `ArgumentException`. | ☑ PASS |
| **T16** | FR-08 | Simpan transaksi ke JSON dan muat ulang di *instance* baru *(AC-03)* | `tracker1` simpan `income` `500000` (`"Tabungan"`) & `expense` `75000` (`"Buku"`) ke file temp JSON, lalu muat ke `tracker2` dan tambah `25000` (`"Cashback"`) | `StorageWarning` kosong; `tracker2.Count` = 2; saldo = `425000`; transaksi baru mendapat `Id` = 3. | ☑ PASS |
| **T17** | FR-08 | Pemulihan saat file JSON penyimpanan rusak *(Edge Case)* | File temp berisi `"{ invalid json content !!!"` dimuat ke `MoneyTracker` | Aplikasi tidak *crash*; `Count` = 0 dan `StorageWarning` terisi pesan peringatan. | ☑ PASS |
| **T18** | FR-09 | Validasi loop input CLI (`ConsoleView`) untuk menu, tanggal, dan bulan salah *(AC-02)* | Simulasi input via `StringReader`: menu (`abc`, `0`, `9`, `4`), tipe (`invalid-type`, `2`), nominal (`-50`, `0`, `45000`), teks (`   `, `Makan Malam`), tanggal (`13-12-2026`, `2026-12-13`), bulan (`2026-13`, `2026/12`, `2026-12`) | Semua input tidak valid ditolak dan meminta ulang hingga menerima nilai valid: `4`, `"expense"`, `45000`, `"Makan Malam"`, `2026-12-13`, dan `(2026, 12)`. | ☑ PASS |