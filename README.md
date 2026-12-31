# Hepta

## 1.1.0 ön sürümü

**Test amaçlı ön sürüm.** Kurulum adımları aşağıdadır. Mevcut bilgisayarınızı güncellemeden önce yalıtılmış bir Windows 11 test ortamında 1.0.0 üzerine kurulum doğrulanmalıdır. Test ederken önce çalışan işleri bitirin ve tepsiden Hepta’yı kapatın. Eski sürümü kaldırmayın. Kurucu mevcut klasörü algılar. Ayarlarınızı uygulamadan dışa aktararak yedekleyebilirsiniz.

- Gezgin’de bir PDF seçin, **Ctrl+Alt+C** ile PNG, JPG veya TXT seçin. Aralığı boş bırakmak tüm sayfaları işler. Örneğin `1-3,5` ilk üç sayfa ile beşinciyi seçer. Çıktı adlarında kaynak sayfa numarası korunur. Görsellerde 72–300 DPI seçilebilir. JPG kalitesi yalnızca JPG için geçerlidir.
- **Ctrl+Alt+E → Görselleri çıkar** PDF içindeki raster görselleri PNG olarak kaydeder. Vektör çizimleri, kırpma ve sayfa efektleri aktarılmaz. Aynı görsel farklı kullanımlar için tekrar çıkabilir. Taranmış PDF’lerde OCR yoktur.
- DOCX ve ODT → TXT, ana gövde metnini UTF-8 olarak yazar. Sayfa düzeni, resimler, numaralandırma, dipnotlar ve üstbilgiler korunmaz.
- XLSX, XLS veya ODS → CSV için sayfaları numarayla seçin. Boş alan tüm sayfaları seçer. Çoklu seçimde numaralandırılmış ayrı dosyalar oluşur. Ayırıcıyı seçebilirsiniz. Yalnızca sade tablolar desteklenir. Boş, formüllü veya karmaşık sayfalar reddedilebilir.
- Çoklu belge işleminde bazı dosyalar başarısız olursa başarılı çıktıları saklayabilir veya kaldırabilirsiniz. Tek belgenin çoklu çıktıları birlikte kaydedilir.
- CSV aktarımında işaretli sayılar korunur. Formül benzeri metinler reddedilir. ODS başlık satırları, sekmeler ve satır sonları aktarılır.
- Belge motoru bölümünde LibreOffice yeniden algılanabilir. **Resmî indirme sayfası** tarayıcıyı açar. Hepta yazılım kurmaz. Bu ön sürümde LibreOffice gerektiren Word, PowerPoint, Excel ve OpenDocument işlemleri ile bunların PDF birleştirmesi doğrulama beklediğinden kapalıdır. LibreOffice kurulumu bu kilidi açmaz. Yazı tipleri, satır ve sayfa sonları Microsoft Office ile farklı olabilir.

Windows 11 x64 için yerel dosya dönüştürme ve düzenleme uygulaması. Hepta, Windows Gezgini’ndeki seçiminiz için imlecin yanında yedi yapraklı bir menü açar. Türkçe ve İngilizce arayüz içerir.

![Hepta genel ekranının çalışan WPF arayüzünden alınan görüntüsü](docs/screenshots/overview.png)

## Kurulum ve ilk işlem

1. Kurulum dosyası yayımlandığında GitHub Releases bölümünden `Hepta-Setup.exe` dosyasını indirin ve çift tıklayın. Yerel derlemelerde dosya `release/` klasöründedir. Sağlama toplamı yanındaki `.sha256` dosyasındadır.
2. Dili, hedef klasörü ve masaüstü kısayolunu seçip **Kur** düğmesine basın. Kurucu çevrimdışı MSI paketini içerir. Hepta imzasızdır. Windows bir güvenlik uyarısı gösterirse dağıtıcının kimliğini ve dosyanın SHA256 değerini kontrol edin.
3. İlk açılışta dili, Windows ile başlatmayı ve bildirimleri seçin.
4. Gezgin’de veya masaüstünde dosya seçin. **Ctrl+Alt+C** ile menüyü açın ve hedef biçime tıklayın. Başka bir uygulamada seçim algılanamazsa **Genel → Dönüştür** üzerinden dosya seçebilirsiniz.
5. Çıktı kaynak dosyanın yanına yazılır. İsim çakıştığında yeni dosya numaralandırılır. Çok sayfalı belge çıktıları ayrı klasörde tutulur.

## Dairesel menü

**Ctrl+Alt+E** düzenleme işlemlerini açar. ZIP, TAR ve 7Z oluşturma, arşiv çıkarma, ad/yol kopyalama, ses, video, TXT ve PDF birleştirme bu menüdedir. Birden çok dosya seçildiğinde uyumsuz yapraklar soluk görünür. Alt yapraktan veya fare tekerleğiyle sayfa değiştirin. ESC veya dışarı tıklama menüyü kapatır. İşlem açıklamasını görmek için yaprağın üzerinde bekleyin. Sağ tık tek işe ait seçenekleri açar.

PDF bölmek için bölümlerin biteceği sayfaları virgülle girin. Örneğin 47 sayfada `14,37` üç dosya üretir. **PDF bölme ve birleştirme sayfa nesnelerini kopyalar.** Seçilebilir metin ve vektör çizimleri sayfada kalır. Belge düzeyindeki imza, yer imi ve etkileşimli form davranışı için çıktı ayrıca kontrol edilmelidir. Kaynak belgeler korunur. Birleştirmede tutamacı sürükleyerek dosyaları sıralayın. Dosya adına tıklayarak varsayılan uygulamada inceleyebilirsiniz.

## Tercihler ve işlem takibi

- **Dairesel menü, Görünüm ve Profiller** menü boyutu, renk, saydamlık, animasyon ve tema ayarlarını içerir. Uzantı ve işlem türünü seçip işlem sırasını sürükleyerek değiştirin. Yıldız ile sabitleyin, görünürlük düğmesiyle gizleyin.
- **Dönüştürme ayarları** kalite, medya kodlama tercihleri ve eşzamanlı iş sayısını belirler. Her Windows codec’i her seçenek birleşimini desteklemez.
- **Kuyruk** bekleyen ve çalışan işleri gösterir. İptal ya da çıktı klasörünü açma düğmesini kullanın. Birleştirme girdilerinin bir kısmı ön kontrolden geçmezse kuyrukta başarılı ve başarısız girdileri inceleyip kısmi çıktıyı saklayabilir veya silebilirsiniz.
- **Geçmiş** yereldir. Dosya adı, işlem, tarih ve durumla filtrelenebilir. Geçmişi temizleme yalnızca kayıtları kaldırır.
- **Ayarlar** dili, otomatik başlangıcı ve JSON içe/dışa aktarmayı yönetir. Pencerenin X düğmesi uygulamayı tepsiye indirir. Tamamen kapatmak için tepsiden **Çıkış** seçin.
- **Güncelleme ve kaldırma** öncesinde işleri tamamlayın ve tepsiden çıkın. Yeni kurucuyu çalıştırın veya Windows Ayarlar → Uygulamalar → Yüklü uygulamalar → Hepta → Kaldır yolunu kullanın. Kullanıcı verileri ve dönüştürülmüş dosyalar uygulama bileşenlerinden ayrı tutulur.

## Sorun giderme

Kısayol kaydedilemiyorsa Kısayollar sayfasından başka bir birleşim seçin. Windows global kayıt çakışmalarını bildirir. Her uygulamanın kendi iç kısayollarını önceden saptamak mümkün değildir. Şifreli, kilitli veya desteklenen alt kümenin dışındaki dosyalarda hata ayrıntısı kuyrukta görünür. Kurulum Windows Installer hizmetine erişim gerektirir. Bu sürümde temiz bir Windows sistemindeki kurulum, güncelleme ve kaldırma henüz doğrulanmadı.

Dosya işlemleri için hesap, sunucu veya ücretli hizmet gerekmez. Yalnızca Hakkında sayfasındaki destek bağlantısına tıkladığınızda tarayıcı açılır. Geliştirici Zirad. Kaynak kod lisansı ve destek adreslerinin yayın onayı Zirad’a aittir.

[Biçimler](SUPPORTED_FORMATS.md) · [Test raporu](TEST_REPORT.md) · [Derleme](docs/BUILD.md) · [GitHub yayın kılavuzu](docs/GITHUB_RELEASE_GUIDE_TR.md) · [English](README_EN.md)
