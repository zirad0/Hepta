# Değişiklikler

## 1.1.0 ön sürümü — 31 Aralık 2026

- PDF sayfa seçimi, DPI, JPEG kalitesi, PDFium metin katmanı ve gömülü raster görsel çıkarma eklendi.
- DOCX/ODT gövde metni ile XLS/XLSX/ODS çoklu CSV dışa aktarımı yerel olarak çalışır.
- Belge profilleri, TR/EN işlem pencereleri ve kısmi başarı kararı eklendi. Eski profil sırası korunur.
- Windows kurucusu yeni ürün kodunu ve önceki yükseltme kodunu kullanır. Canlı yükseltme testi bekliyor.
- LibreOffice motor yolu test aşamasında ve normal derlemede kapalı. Güvenlik ve gerçek belge testleri bitmeden yayımlanmayacak.

### 31 Aralık hata düzeltmeleri

- CSV aktarımı eksi ve artı işaretli sayıları korur. İfade ve formül benzeri değerler reddedilir.
- ODS başlık satırları, özel boşluklar, satır sonları ve sekmeler aktarılır. Tekrarlanan hücrelerin boyut sınırı denetlenir.
- Toplu işlemler geçici dosyaları görev için seçilen hedef klasörde hazırlar.
- Toplu işlerde bekleyen çıktının boyutu ve tarihi aynı kalsa bile içerik değiştiğinde saklama ve silme durdurulur.
- Karışık seçimlerde tüm dosyaların desteklemediği PNG/JPG geçişi kapatıldı.

## 1.0.0 yayın adayı

İlk Windows x64 sürümü. V3 radyal menü, yerel biçim dönüşümleri, belge ve arşiv araçları, tepsi, sıra, geçmiş, profiller ve iki dilli kurucu eklendi. Destek ve test durumları SUPPORTED_FORMATS.md ve TEST_REPORT.md dosyalarındadır.
