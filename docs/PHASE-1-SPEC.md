# Spesifikasi Fasa 1 — Foundation

Fasa 1 menghasilkan gelung permainan yang boleh dimainkan dari penubuhan syarikat sehingga operasi harian: masa berjalan, wang berubah, produk dijual, stok bergerak, pelanggan membeli, dan pekerja dibayar.

UI tanpa simulasi tidak dikira siap. Skrin Fasa 2 dan Fasa 3 boleh kelihatan terkunci, tetapi skrin Fasa 1 mesti mengubah keadaan permainan.

Keputusan terbuka menggunakan cadangan dalam `docs/DESIGN-DECISIONS.md` sehingga pemilik projek menukarnya.

## Matlamat pemain

1. Cipta permainan baru pada 1 Januari 1892.
2. Namakan pengasas, syarikat, dan jenama.
3. Pilih satu industri permulaan yang sah pada 1892.
4. Buka sekurang-kurangnya satu premis jualan.
5. Keluarkan atau beli stok produk, tetapkan harga, dan jual.
6. Upah pekerja dan bayar gaji.
7. Jalankan masa, lihat laporan, simpan ke salah satu daripada tiga slot.

## Aliran skrin

```
Menu utama
  -> Permainan baru
  -> Muat Slot 1 / 2 / 3
  -> Tetapan
Permainan baru
  -> Nama pengasas
  -> Nama syarikat dan jenama
  -> Pilih industri
  -> Sahkan modal permulaan
Dashboard (landscape, sidebar)
  -> Kewangan
  -> Produk
  -> Kedai
  -> Pekerja
  -> Kalendar
  -> Laporan
  -> Simpan / Muat
```

Navigasi Factory, R&D, dan Awards Centre dipaparkan terkunci pada Fasa 1.

## Sistem dan peraturan

### S1. Kalendar dan masa

- Tarikh mula: 1892-01-01.
- Unit dalaman: hari.
- Pemain boleh jeda, main, dan pilih kelajuan.
- Setiap hari: jualan, kos operasi, kehadiran pekerja, dan auto-save berkala.
- Setiap bulan: sewa, gaji jika dibayar bulanan, dan ringkasan.
- Setiap tahun: laporan tahunan.
- Tarikh 15 Disember disimpan dalam kalendar untuk anugerah kemudian. Majlis 3D tidak dibina dalam Fasa 1.

### S2. Syarikat dan jenama

- Satu syarikat aktif dalam Fasa 1.
- Medan: nama syarikat, nama jenama, industri, tahun ditubuhkan, reputasi, tunai.
- Reputasi 0–100. Naik jika stok ada dan harga munasabah; turun jika kehabisan stok atau harga terlalu tinggi.
- Save menyimpan `companies[]` supaya syarikat kedua boleh ditambah kemudian tanpa pecah format.

### S3. Kewangan

Lejar tunai dengan catatan:

- modal permulaan;
- hasil jualan;
- kos stok;
- sewa;
- gaji;
- kos operasi kedai;
- bayaran pinjaman, jika pinjaman Fasa 1 dibuka.

Paparan: baki, aliran tunai hari/bulan, dan senarai transaksi.

Pinjaman ringkas dibenarkan pada Fasa 1 kerana GDD menyenaraikan kewangan dan pinjaman dalam sistem perniagaan. Pelabur dan saham kekal Fasa 2.

Peraturan pinjaman cadangan:

- had berdasarkan reputasi dan hasil;
- faedah bulanan;
- bayaran automatik jika tunai cukup;
- amaran jika tunai tidak cukup; muflis jika hutang tertunggak melepasi ambang.

### S4. Produk dan stok

- Katalog produk diikat pada industri dan tahun buka.
- Pemain mencipta tawaran produk: nama, harga jual, kualiti asas.
- Stok gudang syarikat dan stok setiap kedai.
- Fasa 1: stok diperoleh melalui **pembelian pembekal** atau pengeluaran bengkel ringkas dengan kapasiti tetap. Kilang penuh ialah Fasa 2.
- Jualan menolak stok. Stok 0 menghentikan jualan produk itu.

### S5. Kedai fizikal

- Buka premis dengan kos pendahuluan dan sewa.
- Setiap kedai ada kapasiti pelanggan harian, pekerja minimum, dan inventori.
- Harga, stok, dan reputasi mempengaruhi unit terjual.
- Cawangan tambahan dibenarkan dalam bandar permulaan jika tunai cukup. Pengembangan antarabangsa ialah Fasa 2.

### S6. Pesanan jarak jauh

Pelaksanaan Fasa 1 bagi “kedai online”:

- Saluran katalog/mail-order, berfungsi offline.
- Pelanggan simulasi menjana pesanan setiap hari.
- Pesanan menggunakan stok gudang.
- Pesanan gagal jika stok tiada; reputasi turun sedikit.
- UI menggunakan label zaman. Selepas 1995, label boleh menjadi kedai web tanpa menukar gelung teras.

### S7. Pelanggan

- Bukan individu berterusan; kumpulan permintaan harian.
- Permintaan bergantung pada tahun, reputasi, harga, ketersediaan stok, dan bilangan kedai.
- Laporan menunjukkan unit diminta, unit terjual, dan jualan hilang kerana stok habis.

### S8. Pekerja

Peranan Fasa 1:

- jurujual;
- kerani pesanan;
- pengurus kedai.

Setiap pekerja: nama, peranan, gaji, kemahiran, semangat.

Kesan:

- kedai tanpa jurujual menjual jauh lebih sedikit;
- gaji tertunggak menurunkan semangat dan kemudian prestasi;
- pemain boleh upah dan buang pekerja.

Latihan mendalam dan jabatan besar boleh menunggu Fasa 2.

### S9. Simpanan

- Slot 1, Slot 2, Slot 3.
- Auto-save ke fail berasingan, tidak menimpa slot manual secara senyap.
- Manual save menulis slot yang dipilih.
- Backup: salin slot ke fail sandaran bertarikh pada peranti, dan benarkan pulihkan.
- Setiap save ada `saveVersion`, tarikh permainan, dan cap masa sebenar.
- Muat save lama: jika versi lebih lama, jalankan penukar; jika lebih baru, tolak dengan mesej jelas.

### S10. Menu dan tetapan

- Permainan baru meminta pengesahan jika slot sasaran sudah ada data.
- Bahasa UI mengikut O02.
- Tiada akaun, tiada log masuk, tiada kedai dalam aplikasi.

## Keadaan menang dan kalah Fasa 1

Fasa 1 tidak menamatkan kempen. Tiada skrin “tamat permainan wajib”.

Keadaan gagal lembut:

- tunai negatif berpanjangan;
- pinjaman mungkir;
- tiada kedai dan tiada stok, dengan pilihan pinjaman atau jual aset.

Pemain boleh terus bermain merentas tahun. Kandungan industri kemudian muncul apabila tahun dan syarat dipenuhi, walaupun kilang/R&D penuh belum ada.

## UI Fasa 1

Wajib:

- landscape;
- sidebar;
- butang cukup besar untuk jari;
- teks mudah dibaca;
- sekurang-kurangnya satu carta aliran tunai;
- jadual produk, stok, pekerja, dan transaksi;
- maklum balas serta-merta selepas tindakan (buka kedai, ubah harga, upah).

## Ujian terima Fasa 1

Fasa 1 belum ditutup sehingga semua ini lulus:

1. Permainan baru boleh disiapkan tanpa ralat.
2. Masa bergerak dan tarikh UI sepadan dengan keadaan save.
3. Jualan kedai fizikal mengurangkan stok dan menambah tunai.
4. Pesanan jarak jauh berjalan dalam mod pesawat / tanpa rangkaian.
5. Gaji dan sewa ditolak pada jadual yang ditetapkan.
6. Kehabisan stok menghentikan jualan produk itu.
7. Upah dan buang pekerja mengubah kapasiti jualan.
8. Simpan ke Slot 1, keluar, muat semula: tarikh, tunai, stok, kedai, dan pekerja sama.
9. Auto-save tidak memadam Slot manual.
10. Backup boleh dipulihkan.
11. UI landscape pada sekurang-kurangnya satu telefon Android sebenar: butang boleh ditekan, teks tidak terpotong pada papan pemuka.
12. Tiada laluan UI ke pembelian dalam aplikasi.

## Di luar skop Fasa 1

- Kilang penuh dan barisan pengeluaran.
- Pokok R&D.
- Syarikat pesaing AI.
- Peta antarabangsa.
- Saham dan pelabur.
- Majlis anugerah 3D.
- Pengambilalihan.
- Beberapa syarikat dimainkan serentak.
- Muat turun aset tambahan.
- Pipeline APK produksi dan pengoptimuman akhir (itu Fasa 3; binaan debug Android masih perlu untuk ujian Fasa 1).
