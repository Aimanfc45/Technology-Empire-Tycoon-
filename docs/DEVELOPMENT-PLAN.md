# Pelan pembangunan

Status: perancangan. Kod permainan belum bermula.

Rujukan:

- Spesifikasi induk: `docs/GDD-v1.0.md`
- Keputusan: `docs/DESIGN-DECISIONS.md`
- Skop uji Fasa 1: `docs/PHASE-1-SPEC.md`
- Kandungan zaman: `docs/TECH-TIMELINE.md`

## Prinsip kerja

1. Sistem mesti berfungsi, bukan sekadar skrin.
2. Siapkan dan uji satu fasa sebelum membuka fasa seterusnya.
3. Simpan save berversi sejak binaan pertama.
4. Setiap perubahan kod melalui cawangan dan pull request; jangan tulis terus ke `main` tanpa semakan.
5. Jangan padam atau tulis ganti save sampel / binaan stabil tanpa sandaran.

## Susunan kerja

### P0 — Perancangan (semasa)

- Kunci GDD v1.0 dalam repository.
- Catat keputusan terbuka.
- Tetapkan skop uji Fasa 1.

Keluar P0 apabila pemilik projek mengesahkan atau menerima cadangan lalai untuk enjin, bahasa UI, dan saluran “online” 1892.

### P1 — Foundation

Urutan binaan dicadangkan:

1. Rangka projek, landscape, menu utama, tiga slot kosong.
2. Kalendar, jeda, dan kelajuan masa.
3. Penubuhan syarikat dan papan pemuka.
4. Lejar kewangan.
5. Katalog produk dan stok.
6. Kedai fizikal dan jualan harian.
7. Pesanan jarak jauh offline.
8. Pekerja dan gaji.
9. Auto-save, manual save, backup.
10. Laporan, carta, dan ujian telefon.

Pintu keluar: senarai ujian dalam `docs/PHASE-1-SPEC.md` lulus.

### P2 — Empire Expansion

- Kilang dan pengeluaran.
- R&D.
- Industri tambahan mengikut garis masa.
- Pesaing AI offline.
- Bandar / negara tambahan.
- Pelabur dan saham.
- Syarikat kedua milik pemain.

### P3 — Global Domination

- Majlis anugerah 3D pada 15 Disember.
- Pengambilalihan.
- Persaingan global.
- Teknologi masa depan.
- Pencapaian dan sejarah syarikat.
- Prestasi Android, pipeline APK, dan ujian telefon sebenar.

## Cadangan struktur repository kemudian

Struktur ini untuk digunakan apabila kod bermula, bukan diwujudkan dalam commit perancangan ini.

```
docs/                  spesifikasi
game/                  projek enjin
game/sim/              simulasi tanpa UI
game/ui/               skrin landscape
game/data/             industri, produk, tahun
game/save/             penulis, pembaca, penukar versi
tests/                 ujian simulasi
tools/android/         skrip binaan APK
```

## Risiko utama

| Risiko | Kesan | Mitigasi |
| --- | --- | --- |
| Masa “tahun” tidak cukup untuk anugerah | Sistem anugerah pecah kemudian | Kalendar harian sejak Fasa 1 |
| Kedai online 1892 | Pemain keliru atau kandungan anakronistik | Katalog/mail-order, label ikut zaman |
| Semua industri dibuka awal | Pokok teknologi tidak bermakna | Industri 1892 terhad; yang lain dibuka ikut tahun |
| UI siap, simulasi kosong | Melanggar prinsip GDD | Ujian terima berdasarkan perubahan save/state |
| Save pecah antara fasa | Pemain hilang kemajuan | `saveVersion` + penukar |
| Prestasi telefon | UI tycoon penuh carta | Simulasi data dulu; had animasi; uji telefon awal |
| Skop terlalu luas | Fasa 1 tidak pernah ditutup | Tolak kilang, AI, 3D, dan saham dari Fasa 1 |

## Definisi siap satu fasa

Satu fasa siap hanya jika:

- semua sistem dalam skop mengubah keadaan permainan;
- ujian terima fasa itu lulus;
- save fasa itu boleh dimuat semula;
- isu yang diketahui dicatat;
- pemilik projek boleh memasang atau menjalankan binaan ujian.
