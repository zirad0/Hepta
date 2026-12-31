# Hepta 1.1.0 — 31.12.2026
## %5 — kaynak kurtarma ve inceleme
- Masaüstünde sadece kısayol vardı. Hepta_GitHub_Duzeltilmis.zip arşivinden boş proje klasörüne v1.0.0 kaynakları çıkarıldı. Kurulu uygulama 1.0.0.0. PDFium mevcut kurulumdan sabit SHA-256 ile doğrulandı.
- WPF, PDFium, Workbook, Pending, AsyncLocal OutputOptions, profil ve MSI akışları incelendi. Git geçmişi arşivde yok. Push ve yayın yok.
- Devam eden çalışma ve sıradaki adım PDF aralıkları, görseller ve çoklu sayfa CSV. Sonra isteğe bağlı Office motoru, UI, testler, belgeler ve yükseltme paketi.
- LibreOffice bulunamadı. Henüz test veya dağıtım doğrulaması yapılmadı. Orijinal arşiv ve kurulum korunuyor.

## %27 — PDF ve tablo çekirdeği
- PDFium ile seçilen sayfaların metni, OCR uyarısı, iç içe PDF nesnelerinden PNG, sayfa aralığı, DPI, JPEG kalitesi, CSV ayırıcı ve sayfa numarası seçimleri eklendi. Var olan geçici klasör ve kuyruk korunuyor.
- Derlemedeki yerel değişken çakışmaları giderildi. 159 geçti, 0 hata, 1 atlandı (Win32 5 genel kısayol). PNG/JPG boyutları, PDF içindeki görsel, tarama hatası ve eski ayarlar doğrulandı.
- Sırada bağımsız çok sayfalı örnekler, motor ve menü entegrasyonu, güvenlik sınamaları, belgeler ve paket. Office henüz etkin değil.

## %49 — entegrasyon ve ilk paket
- PDF/CSV pencereleri, profil listesi, motor durumu, TR/EN metinleri ve çoklu belge kuyruğunda geçici çıktıları tutma/atma seçeneği hazır. Office için ayrı profil, UNO işçisi, makro ve güncelleme engelleri ve Windows Job Object eklendi. Normal derlemede Office yolları kilitli.
- 162 geçti, 1 kısayol atlandı. tests/documents.py bağımsız XLSX/ODS ve PDF okuma, Türkçe, özel yollar, şifreli/bozuk PDF denetimlerini geçti. Tam disk ve izin hatası simülasyonları ile toplu iş testleri eklendi, henüz çalıştırılmadı.
- İlk kurucu üretildi, ardından yeniden derleme nedeniyle paket karşılaştırması eski EXE tespit etti. Aynı son derlemeden yeniden paketlenmeli. Kurulu uygulama değiştirilmedi.
- C: taramasında soffice.exe yok. İndirme sunucusu DNS çözümlenemiyor. Git init -b main .git yazma izni alamadı. Kaynak arşivi hazırlanacak. Sırada test tekrarı, son paket, belgeler. Gerçek Office ve güncelleme testleri bekliyor.

## %62 — yerel belge işlemleri ve ön sürüm paketi
- DOCX ve ODT ana gövdesi için güvenli yerel TXT yolu tamamlandı. Dış başvurular izlenmiyor. Metin ve CSV için bağımsız içerik testleri geçti. Türkçe ve İngilizce README, değişiklik listesi ve test raporu güncellendi.
- 165 başarılı, 0 hata, 1 atlanan genel kısayol testi. Disk ve erişim hataları simüle edildi. Kurucu ve dosya özetleri eşleşti. Son çalıştırılabilir dosya testi geçti. MSI yükseltme aralığı ve eylem sırası statik doğrulandı. Gerçek yükseltme bekliyor.
- Kurucu SHA-256 değeri 1b87505d935545c51b3c4f0860dd397da0fe97cbd6d61ed80fdfcda559ea8d88. Bu yalnızca ön sürüm. Kullanıcıya ait kurulum ve ayarlar değiştirilmedi.
- Office ön kontrolünde 100 slayt, 12 sayfalık DOCX, 2 sayfalı XLSX ve 6 ret senaryosu geçti. OfficeProbe derlendi, tests/office_matrix.py motor yokken kod 3 ile durdu. Bu dosyaların LibreOffice dönüşümü henüz test edilmedi. Normal sürümde bu işlemler pasif.
- Sonraki adım kaynak arşivini doğrulamak. Sonrasında docs/BUILD.md adımlarıyla ağsız Windows 11 test ortamında izinli LibreOffice kurulumu, UNO güvenlik ve dönüşüm testleri, eski DOC/PPT/XLS ve ODP örnekleri, makro ve uzak içerik engelleme, eşzamanlı oturum ve gerçek yükseltme. Windows erişim engeli kalkınca kısayol testi tekrarlanmalı.
- Kalan iş yükünün büyük kısmı gerçek Office sonuçlarının ve güvenli yükseltmenin doğrulanmasıdır. Git geçmişi arşivde yok. Onaysız yükleme ve yayın yapılmadı.

## %64 — kaynak doğrulama
- Kaynak ZIP dosyasının 87 girdisi, kaynak kopyalarıyla SHA-256 düzeyinde eşleşti. Kurucu, DLL, günlük, önbellek ve kullanıcı ayarları arşivde yok. Temiz klasöre açılan arşiv, doğrulanmış yerel PDFium ile yeniden derlendi. Bağımsız belge testleri tekrar geçti.
- Yerel ön sürüm dosyaları release altında. Dağıtım onayı verilmedi. Gerçek LibreOffice dönüşümleri, güvenlik izolasyonu ve gerçek v1.0.0 yükseltmesi doğrulanana kadar sürüm açık kalacak. Kalan testler ve sıralama bir önceki bölümde.

## %65 — hata düzeltme turu
- XLSX negatif sayılarının reddi ve ODS metinlerinde boşluk ve satır sonu kaybı düzeltmeden önce tekrarlandı. İşaretli sayılar formül kontrollerini gevşetmeden desteklendi. ODS başlık satırı, boşluk, sekme, satır sonu ve aşırı büyüyen çıktı testleri geçti.
- Toplu işlem beklerken boyut ve tarih değişmeden içerik değişirse SHA-256 kontrolü silmeyi engelliyor. İki denemede geçici klasör testi hata verdi. Görev ayarı yerine ortam ayarından hedef seçilmesi düzeltildi. PNG/JPG geçişi karışık seçimde iki hedef de desteklendiğinde kullanılabilir.
- Tam testlerin, paket ve SHA-256 kontrollerinin tekrarı sürüyor. Önceki kurucu özeti yeni paket için geçerli olmayacak. LibreOffice ve yerinde yükseltme doğrulamaları halen bekliyor.

## %66 — yenilenen ön sürüm
- Tam tur 167 başarılı, 0 hata, 1 atlandı (Win32 genel kısayol çakışması). Önceki geçici klasör hatası giderildi. Bağımsız belge örnekleri, MSI yükseltme kayıtları, kurucu içeriği ve paketlenmiş EXE testi geçti.
- Güncel Hepta-Setup.exe SHA-256 değeri a3d2f01a0e8dce3d219921ed0a202082c1094f01562bb83ea4b459abfaa4e993. Bu değer önceki ön sürümün özetinin yerine geçer.
- Devam için TEST_REPORT.md ve docs/BUILD.md içindeki gerçek LibreOffice ve Windows yükseltme kontrolleri gerekiyor. Kurulu uygulama ve kullanıcı dosyaları değiştirilmedi. GitHub yayını yok.

## v1.1.0 ön sürüm hazırlığı
- Kullanıcı GitHub ana dalına yükleme, ön sürüm yayımlama ve iki sitedeki indirme adreslerini güncelleme izni verdi. Bu karar kararlı sürüm testlerinin yerine geçmez.
- Dağıtım dosyaları kaynak ağacının dışında. Web güncellemesi yerel kopyalarda eski sayfalar üzerinde doğrulandı. Canlı yayın ve indirme doğrulaması ayrı yapılmalı.
