# TECHNOLOGY EMPIRE TYCOON

Master Game Design Document — Version 1.0

Tagline: Build Your Empire. Create the Future.

Dokumen ini ialah spesifikasi induk awal. Teks di bawah mengekalkan kandungan asal pemain/pemilik projek. Keputusan reka bentuk yang belum dinyatakan ada dalam `docs/DESIGN-DECISIONS.md`. Skop Fasa 1 yang boleh diuji ada dalam `docs/PHASE-1-SPEC.md`.

---

## 1. Identiti permainan

- Nama rasmi: Technology Empire Tycoon
- Genre: Business Management & Technology Tycoon
- Platform: Android
- Format: APK
- Orientasi: Landscape
- Gaya: PC-style Tycoon adapted for mobile
- Grafik: 2D management interface with selected 3D presentation
- Permulaan permainan: Tahun 1892
- Mod permainan: Offline-first

## 2. Konsep utama

Pemain bermula sebagai usahawan pada tahun 1892 dan membina syarikat sendiri sehingga menjadi empayar teknologi antarabangsa.

Pemain bebas menentukan nama syarikat, jenama, industri dan strategi perniagaan.

Tiada satu laluan perniagaan wajib.

## 3. Industri teknologi

Permainan merangkumi pelbagai industri:

- Elektronik dan telefon.
- Komputer, laptop dan tablet.
- Peralatan rumah seperti aircond, peti sejuk dan mesin basuh.
- Automotif dan kenderaan elektrik.
- Telekomunikasi.
- Robotik dan automasi.
- Aeroangkasa dan satelit.
- Teknologi perubatan.
- Perisian, AI dan cloud computing.
- Tenaga dan teknologi alam sekitar.

Teknologi dan produk perlu dibuka mengikut perkembangan zaman yang sesuai.

## 4. Sistem perniagaan

- Penubuhan syarikat dan jenama.
- Pembangunan produk.
- Kedai fizikal.
- Kedai online dan pesanan pelanggan simulasi.
- Kilang dan pengeluaran.
- Pengurusan stok.
- Pekerja dan pengurusan.
- Penyelidikan dan pembangunan (R&D).
- Pemasaran dan reputasi.
- Kewangan, pinjaman dan pelaburan.
- Pengembangan cawangan.
- Pengambilalihan syarikat.

Pemain boleh memiliki beberapa syarikat dalam industri berlainan.

## 5. Sistem sejarah dan masa

Permainan bermula pada 1892 dan bergerak mengikut tahun.

Perkembangan sejarah mempengaruhi:

- Teknologi yang tersedia.
- Jenis produk.
- Mesin dan kaedah pengeluaran.
- Permintaan pelanggan.
- Pasaran dan persaingan.
- Peluang penyelidikan.

## 6. Sistem anugerah

Tarikh rasmi majlis: 15 Disember setiap tahun.

Jadual:

- Oktober: Pencalonan.
- November: Penilaian.
- 15 Disember: Majlis anugerah 3D.

Kategori termasuk:

- Best Innovation.
- Best Product.
- Best Technology Company.
- Best Brand.
- Lifetime Achievement.
- Global Technology Award.

Syarikat pesaing AI juga boleh dicalonkan dan menang.

Ganjaran boleh merangkumi reputasi, permintaan produk, peluang pelaburan dan pengiktirafan.

## 7. Tiga fasa pembangunan

### Phase 1 — Foundation

- Sistem syarikat.
- Kewangan.
- Produk.
- Kedai fizikal dan online.
- Pelanggan.
- Pekerja.
- Kalendar dan sistem masa.

### Phase 2 — Empire Expansion

- Kilang.
- R&D.
- Industri teknologi tambahan.
- Syarikat pesaing AI.
- Pengembangan antarabangsa.
- Pelabur dan saham.

### Phase 3 — Global Domination

- Majlis anugerah 3D.
- Pengambilalihan syarikat.
- Persaingan global.
- Teknologi masa depan.
- Sistem pencapaian dan sejarah.
- Pengoptimuman serta penyediaan APK.

## 8. UI/UX

Reka bentuk premium dan kemas dengan:

- Dashboard utama.
- Sidebar navigasi.
- Paparan kewangan.
- Product Management.
- Store Management.
- Factory Management.
- Research & Development.
- Employee Management.
- Awards Centre.
- Statistics dan Reports.

Keperluan mobile:

- Landscape.
- Kawalan sentuh.
- Butang mesra jari.
- Teks mudah dibaca.
- Carta dan jadual.
- Animasi lancar.
- Responsif terhadap saiz skrin.

## 9. Polisi permainan

- Tiada Pay-to-Win.
- Tiada top-up.
- Tiada mata wang premium berbayar.
- Kemajuan berdasarkan gameplay.
- Teknologi dibuka melalui perkembangan permainan.
- Tiada kelebihan permainan yang perlu dibeli.

## 10. Offline dan simpanan

- Download dan pemasangan awal memerlukan internet.
- Aset tambahan boleh dimuat turun.
- Kebanyakan gameplay boleh dimainkan offline.
- Simulasi pelanggan online shopping berfungsi offline.
- Syarikat pesaing AI berfungsi offline.
- Simpanan permainan disimpan pada peranti.

Tiga slot simpanan:

1. Save Slot 1.
2. Save Slot 2.
3. Save Slot 3.

Sediakan auto-save, manual save dan pilihan backup.

## 11. Teknologi pembangunan

- Grok Build sebagai pembantu pembangunan.
- GitHub sebagai repository kod dan aset.
- Android build pipeline untuk menghasilkan APK.
- Ujian pada telefon Android sebenar.
- Backup kod dan kawalan versi.

## 12. Prinsip pembangunan

1. Semua sistem mesti berfungsi, bukan sekadar UI.
2. Pembangunan dibuat mengikut tiga fasa.
3. Setiap fasa perlu diuji sebelum diteruskan.
4. Pastikan prestasi sesuai untuk telefon Android.
5. Kekalkan keserasian save game apabila boleh.
6. Elakkan kehilangan fail atau menimpa versi stabil tanpa backup.

---

Status projek semasa dokumen ini diterima: Fasa perancangan. Pembangunan kod permainan belum bermula pada commit awal.
