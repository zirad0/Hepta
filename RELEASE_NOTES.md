# Hepta v1.1.0 · Ön sürüm / Pre-release

**Windows 11 x64** · [Hepta-Setup.exe](https://github.com/zirad0/Hepta/releases/download/v1.1.0/Hepta-Setup.exe) · [SHA-256](https://github.com/zirad0/Hepta/releases/download/v1.1.0/Hepta-Setup.sha256)

### Türkçe

- PDF’ten sayfa seçerek PNG, JPG veya TXT oluşturun. Gömülü görselleri ayrı kaydedin.
- DOCX ve ODT gövde metnini çıkarın. XLS, XLSX ve ODS sayfalarını ayrı UTF-8 CSV dosyalarına aktarın.
- Negatif sayılar, ODS boşlukları ve toplu işlem hedef klasörü düzeltildi. Bekleyen dosyaların içeriği işlem öncesinde yeniden kontrol edilir.

**Sınırlamalar** — OCR ve LibreOffice gerektiren işlemler kapalıdır. v1.0.0 üzerine yükseltme henüz gerçek bir kurulumda doğrulanmadı. Ayarlarınızı dışa aktarın ve kurulumdan önce Hepta’yı sistem tepsisinden kapatın. Kurucu imzasızdır. SHA-256 değerini kontrol edin.

### English

- Export selected PDF pages to PNG, JPG or TXT and save embedded images separately.
- Extract DOCX and ODT body text. Export XLS, XLSX and ODS sheets to separate UTF-8 CSV files.
- Fixes cover negative numbers, ODS whitespace, batch destination folders and changed output detection.

**Limitations** — OCR and LibreOffice-dependent actions are unavailable. An in-place upgrade from v1.0.0 has not been validated on a live installation. Export settings and exit Hepta from the system tray first. The installer is unsigned. Verify the SHA-256 checksum before running it.

### Test ortamları / Test environments

Windows 11 x64 üzerinde 167 test geçti, 1 kısayol testi atlandı. [Windows Server 2025](https://github.com/zirad0/Hepta/actions/runs/52919874334) üzerinde 158 test geçti ve 10 test başarısız oldu. Sekiz test WebP/AVIF okuma ve doğrulamayla, ikisi TAR/7Z test arşivi oluşturmayla ilgili. Bu ön sürüm Windows 11 x64 içindir.

Windows 11 x64 passed 167 tests with one shortcut test skipped. The Windows Server 2025 run passed 158 tests and failed 10 involving WebP/AVIF decoding or verification and TAR/7Z fixture creation. This preview targets Windows 11 x64.
