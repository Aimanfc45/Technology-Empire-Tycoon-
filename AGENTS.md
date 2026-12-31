# Arahan ejen — Technology Empire Tycoon

Projek ini ialah permainan Android **Technology Empire Tycoon**. Spesifikasi induk ialah `docs/GDD-v1.0.md`.

## Status

Fasa 1 sedang dibangunkan dalam Unity 6000.7.1f1. Menu utama, permainan baru dan penubuhan syarikat sudah ada. Jangan anggap sistem Fasa 1 yang lain siap sehingga ia diuji.

## Peraturan

- Ikut tiga fasa dalam GDD. Jangan buka kerja Fasa 2 atau Fasa 3 sebelum ujian terima Fasa 1 lulus, kecuali pemilik projek meminta.
- Semua sistem mesti berfungsi. Jangan hantar skrin tanpa gelung simulasi.
- Kekalkan polisi: tiada Pay-to-Win, tiada top-up, tiada mata wang premium.
- Gameplay teras, pesanan jarak jauh, dan pesaing kemudian mesti jalan offline.
- Save: 3 slot, auto-save, manual save, backup, `saveVersion`.
- Orientasi landscape. UI mesra sentuhan.
- Keputusan yang belum dikunci ada dalam `docs/DESIGN-DECISIONS.md`. Jika mengubah cadangan lalai, kemas kini dokumen itu.
- Jangan tulis ganti `main` tanpa backup. Guna cawangan dan pull request.

## Bacaan wajib sebelum kod

1. `docs/GDD-v1.0.md`
2. `docs/PHASE-1-SPEC.md`
3. `docs/DESIGN-DECISIONS.md`
4. `docs/TECH-TIMELINE.md`
5. `docs/DEVELOPMENT-PLAN.md`
