# Keputusan reka bentuk

Dokumen ini mencatat perkara yang Master GDD v1.0 belum tetapkan, cadangan lalai untuk Fasa 1, dan status setiap keputusan.

Status:

- **Dicadangkan** — boleh digunakan untuk memulakan Fasa 1 jika tiada bantahan.
- **Terbuka** — perlu pengesahan pemilik projek sebelum atau semasa Fasa 1.
- **Dikunci** — sudah ditetapkan oleh GDD.

## Dikunci oleh GDD

| ID | Keputusan | Sumber |
| --- | --- | --- |
| D01 | Nama rasmi: Technology Empire Tycoon | GDD §1 |
| D02 | Android, APK, landscape, offline-first | GDD §1, §10 |
| D03 | Mula tahun 1892; tiada laluan perniagaan wajib | GDD §1, §2 |
| D04 | Tiada Pay-to-Win, top-up, atau mata wang premium berbayar | GDD §9 |
| D05 | Tiga slot simpanan, auto-save, manual save, backup | GDD §10 |
| D06 | Pembangunan mengikut 3 fasa; uji setiap fasa sebelum teruskan | GDD §7, §12 |
| D07 | UI pengurusan 2D; persembahan 3D terpilih (majlis anugerah) | GDD §1, §6, §8 |
| D08 | Majlis anugerah 15 Disember; pencalonan Oktober; penilaian November | GDD §6 |

## Percanggahan yang perlu diselesaikan

### C01 — Kalendar anugerah lawan masa mengikut tahun

GDD §5 kata permainan bergerak mengikut tahun. GDD §6 memerlukan Oktober, November, dan 15 Disember.

**Cadangan:** simulasi harian dalaman, dengan kawalan pemain untuk jeda, 1 hari, 1 minggu, dan 1 bulan. Laporan tahunan dikumpul pada 31 Disember. Anugerah menggunakan tarikh sebenar dalam tahun permainan.

### C02 — Kedai online pada 1892

GDD Fasa 1 merangkumi kedai online, tetapi internet pengguna tidak wujud pada 1892.

**Cadangan:** Fasa 1 menggunakan **pesanan katalog / mail-order** sebagai saluran jarak jauh. Label UI awal: “Pesanan Jarak Jauh”. Saluran bertukar kepada telefon/telegraf, kemudian laman web, mengikut tahun. Simulasi pesanan kekal offline.

### C03 — Industri penuh lawan zaman 1892

Senarai industri GDD §3 merangkumi komputer, AI, satelit, dan EV. Item ini tidak boleh dijual pada 1892.

**Cadangan:** pemain memilih industri permulaan daripada set yang wujud pada 1892. Industri lain kekal dalam data permainan dan dibuka oleh tahun + syarat kemajuan. Lihat `docs/TECH-TIMELINE.md`.

### C04 — Kilang dan R&D dalam UI, tetapi Fasa 2

GDD §8 menyenaraikan Factory Management dan R&D. GDD §7 meletakkan sistem itu dalam Fasa 2.

**Cadangan:** Fasa 1 memaparkan item navigasi terkunci dengan sebab kunci. Data produk Fasa 1 masih ada stok dan kos unit, tanpa simulasi kilang penuh.

### C05 — Beberapa syarikat pada Fasa 1

GDD §4 membenarkan beberapa syarikat. Fasa 1 menyenaraikan “sistem syarikat” tanpa nyatakan bilangan.

**Cadangan:** Fasa 1 menyokong **satu syarikat aktif**. Struktur save sedia untuk berbilang syarikat. Membuka syarikat kedua ialah Fasa 2, bersama pengembangan empayar.

## Keputusan terbuka

| ID | Soalan | Cadangan lalai | Mengapa |
| --- | --- | --- | --- |
| O01 | Enjin permainan | Godot 4.x, GDScript | UI 2D + 3D anugerah dalam satu projek; eksport Android; tiada royalti |
| O02 | Bahasa UI | Melayu lalai, Inggeris sebagai bahasa kedua | GDD ditulis dalam Melayu; istilah perniagaan kekal jelas |
| O03 | Mata wang | Unit generik `$` tanpa inflasi sejarah penuh pada Fasa 1 | Inflasi 1892–masa depan merumitkan imbangan awal |
| O04 | Lokasi permulaan | Satu bandar rekaan di pasaran domestik | Peta dunia penuh ialah Fasa 2 |
| O05 | Versi Android minimum | Android 8.0 (API 26), sasaran landscape telefon dan tablet | Liputan peranti luas tanpa API terlalu lama |
| O06 | Nama pemain / avatar | Nama pengasas wajib; avatar 2D ringkas | Cukup untuk identiti tanpa sistem watak |
| O07 | Kelajuan masa lalai | 1 saat nyata ≈ 1 hari permainan pada kelajuan 1x | Tycoon mudah diikuti pada telefon |
| O08 | Muat turun aset tambahan | Tangguh ke Fasa 3; Fasa 1 dibungkus dalam APK | Kurangkan pergantungan rangkaian semasa asas dibina |
| O09 | Kos kewangan permulaan | Buka kedai $4,000; gaji semasa diambil bekerja: jurujual $80, kerani $70, pengurus $120. Tiada pinjaman atau overdraf lagi, jadi bayaran yang melebihi tunai ditolak. | Jumlah ini belum dikunci dalam GDD, dan diperlukan supaya lejar merekod kos sebenar. |

## Cadangan seni bina

Jika O01 diterima:

1. **Simulasi tulen** dalam modul tanpa nod UI. Setiap sistem Fasa 1 ialah data + fungsi: masa, syarikat, kewangan, produk, stok, kedai, pelanggan, pekerja.
2. **UI hanya membaca dan menghantar arahan** kepada simulasi.
3. **Save JSON berversi** (`saveVersion`). Loader menaik taraf save lama apabila boleh.
4. **Kandungan didorong data**: industri, produk, peranan pekerja, dan peristiwa tahun dalam fail data, bukan dikodkan keras dalam skrin.
5. **Ujian simulasi** berjalan tanpa peranti. Ujian sentuhan dan prestasi pada telefon sebenar kekal wajib sebelum fasa ditutup.

## Polisi yang tidak boleh dilonggarkan

- Tiada kedai dalam aplikasi, iklan berganjaran permainan, atau pintasan berbayar.
- Pesanan “online” dan pesaing kemudian mesti berfungsi tanpa internet.
- Jangan bina UI sahaja tanpa gelung simulasi yang mengubah wang, stok, masa, dan reputasi.
