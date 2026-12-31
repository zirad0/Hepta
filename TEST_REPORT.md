# Hepta 1.1.0 ön sürüm doğrulaması

31 Aralık 2026 · Windows x64 · Yalnızca ön sürüm

| Kontrol | Sonuç |
| --- | --- |
| C# derleme ve kurucu üretimi | Başarılı |
| Otomatik uygulama testleri | 167 geçti, 0 hata, 1 atlandı. Genel kısayol çakışmasında Win32 erişim hatası 5. |
| Bağımsız belge testi | DOCX ve ODT gövde metni, Word sayfa sonu ve tablo, Türkçe karakterler, XLSX ve ODS çoklu CSV, alıntı ve ayırıcı, PDF sayfa metni, PNG/JPG boyutu ve piksel içeriği doğrulandı. |
| PDF ve tablo kontrolleri | Gömülü görüntü, taranmış PDF uyarısı, bozuk ve parola korumalı PDF reddi, BIFF8 XLS çoklu sayfa ve seçim geçti. |
| Dosya işlemleri | İptal, değişen kaynak, eşzamanlı çakışma, uzun ad, özel karakter, eski profil ve tutma/atma testleri geçti. Disk doluluğu ile izin reddi hata enjeksiyonu kullanılarak sınandı. |
| Kurucu | MSI içindeki CAB açıldı. EXE ve PDFium SHA-256 eşleşti. Paketlenen uygulamanın çevrimdışı açılış ve dönüşüm testi geçti. Ürün kodu, yükseltme kodu, sürüm aralığı ve eylem sırası statik olarak doğrulandı. |
| Office ön kontrolü | 100 slayt, 12 sayfa sonlarıyla ayrılmış Word bölümü ve iki Excel sayfası oluşturuldu. Altı riskli paket örneği reddedildi. Bu test dosya dönüştürmez. |
| Office dönüşümü | Motor yok. Test aracı kod 3 ile durdu. LibreOffice gerektiren işlemler kapalıdır. |

## Hata düzeltmelerinin yeniden sınanması

İşaretli sayı ve formül ayrımı, ODS başlıkları, satır sonları, sekmeler, boşluklar ve genişleme sınırı doğrulandı. Seçilen klasörde geçici çıktı oluşturma ve aynı boyutla aynı tarihe sahip değiştirilmiş dosyayı silmeme testi geçti. Kurucudaki uygulama aynı test derlemesiyle eşleşti.

## Bekleyen doğrulamalar

- Ağsız, yalıtılmış bir Windows test ortamında LibreOffice UNO dönüşümleri, büyük sunum, eski formatlar, makro ve harici bağlantı güvenliği, sürüm uyumluluğu ve açık kullanıcı oturumunun korunması.
- Gerçek Windows 11 v1.0.0 kurulumu üzerine yükseltme, geri alma, başlangıç tercihi ve masaüstü kısayolu. Kullanıcının mevcut kurulumuna dokunulmadı.
- Gerçek dolu disk ve yazma izinleri, genel kısayol çakışması ve fiziksel farklı DPI ekranlarında elle kontrol.

Tekrar çalıştırma adımları [BUILD.md](docs/BUILD.md) içindedir.

### Test ortamları / Test environments

Windows 11 x64 üzerinde 167 test geçti, 1 kısayol testi atlandı. [Windows Server 2025](https://github.com/zirad0/Hepta/actions/runs/52919874334) üzerinde 158 test geçti ve 10 test başarısız oldu. Sekiz test WebP/AVIF okuma ve doğrulamayla, ikisi TAR/7Z test arşivi oluşturmayla ilgili. Bu ön sürüm Windows 11 x64 içindir.

Windows 11 x64 passed 167 tests with one shortcut test skipped. The Windows Server 2025 run passed 158 tests and failed 10 involving WebP/AVIF decoding or verification and TAR/7Z fixture creation. This preview targets Windows 11 x64.
