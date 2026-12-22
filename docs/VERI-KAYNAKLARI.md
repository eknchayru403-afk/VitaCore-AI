# Besin verileri ve hesaplama sınırları
- Lif alanı gram/100 g yenilebilir porsiyon olarak tutulur. NULL, veri bilinmiyor anlamında; sıfır değildir.
- Siyah zeytin: USDA SR Legacy 169094 (konserve olgun zeytin), 1.6 g/100 g: https://foodcompositionafrica.com/foods/usda-169094.html ; asıl veri tabanı https://fdc.nal.usda.gov/
- Yeşil zeytin 3.3, haşlanmış brokoli 3.3: USDA National Nutrient Database: https://www.nal.usda.gov/sites/default/files/page-files/Total_Dietary_Fiber.pdf
- Elma 2.4, avokado 6.7, pişmiş sade bulgur 4.5, pişmiş mercimek 7.9: USDA tablosu, https://odphp.health.gov/sites/default/files/2019-09/2015-2020_Dietary_Guidelines.pdf
- Muz 2.6, badem 12.5, portakal 2.2: USDA referans tablosu https://odphp.health.gov/sites/default/files/2019-09/Scientific-Report-of-the-2015-Dietary-Guidelines-Advisory-Committee.pdf
- Tam buğday ekmeği 7 (yuvarlanmış): https://www.ncbi.nlm.nih.gov/books/NBK589559/table/usdaddb12.tab1/
- Sade hayvansal ve süzülmüş sade çay ürünleri: lif içermez kabul edilir; ek malzemeli tarifler bu kategoriye dahil edilmez.
- Genel katalog adları referans gıdanın benzeri olarak eşleştirildi; zeytin çeşidi/kürleme ve pilav tarifi farkı nedeniyle kesin analiz değildir. Mevcut dolu değerler üzerine yazılmaz. Kaynak eşleştirilemeyen yemekler manuel girilir veya AI tahmini olarak işaretlenir. Diğer katalog kalori/makro değerleri önceki projeden gelmektedir, bu çalışmada tümü bağımsız doğrulanmadı.
- Aktif yaşamın enerji tahmini üzerindeki önemi: NIDDK https://www.niddk.nih.gov/bwp ve Health Canada https://www.canada.ca/en/health-canada/services/food-nutrition/healthy-eating/dietary-reference-intakes/tables/equations-estimate-energy-requirement.html . İki anket alanından türetilen katsayı, eğitim amaçlı basit bir yaklaşımdır; doğrulanmış klinik ölçüm değildir. Kalori referansı yalnızca tahmini bakım enerjisidir; kilo hedefi niyet olarak saklanır, otomatik açığa/fazlaya dönüştürülmez. Makro/lif/su referansları yaklaşık demo hesabıdır.


## Web aktivite kayıtları
- [2024 Adult Compendium of Physical Activities](https://pacompendium.com/adult-compendium/): 19–59 yaş referans aktivite kodları; yürüyüş, koşu, bisiklet, kuvvet, yüzme, dans ve ev egzersizi açıklamaları.
- [2024 Adult Compendium güncellemesinin araştırma makalesi](https://pmc.ncbi.nlm.nih.gov/articles/PMC10818145/): MET yaklaşık 1 kcal/kg/saat olarak yorumlanır. Eğitim amaçlı brüt enerji tahmininde bu yaklaşık ilişki kullanılır. Bireysel ölçüm değildir.
- Günlük adım toplamı ayrı tutulur, aynı gün tekrar girilince güncellenir. Adım sayısından tek başına enerji tahmini yapılmaz. Diğer aktiviteler ve referans yaş aralığı dışında enerji tahmini gösterilmez. Eski sabit dakika başı değerler yeni web tahmininde kullanılmaz. Tahmin hiçbir beslenme referansından çıkarılmaz.

## Masaüstü katalog ve geçmiş kayıt güncellemesi
- USDA toplam diyet lifi tablosu (g/100 g): [Total Dietary Fiber](https://www.nal.usda.gov/sites/default/files/page-files/Total_Dietary_Fiber.pdf). Kuru sade yulaf ezmesi, çiğ çilek, İngiliz cevizi, haşlanmış sade nohut ve sade pişmiş makarna eşleşmeleri eklendi.
- Sade peynirler, ayran ve sade süzülmüş ton balığı, lif içermeyen hayvansal ürün olarak ele alınır; katkılı çeşitler farklı olabilir. Tarifi belirsiz çorbalar, köfteler, salatalar ve fasulye yemeklerinin lifi bilinmiyorsa NULL kalır.
- Masaüstü, web ile aynı aktivite referans sınıfını kullanır. Adım, su ve egzersiz geçmişi profil/tarih bazında saklanır. Eski egzersizlerin sabit dakika başı katsayısı yeni enerji tahminine çevrilmez.
- Yeni masaüstü öğünleri kayıt anındaki besin değerlerini saklar. Katalog değişiklikleri geçmiş öğün miktarlarını değiştirmez. Eski öğünlerin özgün toplam enerjisi korunur; geçmiş makrolar bulunmadığından geçiş anındaki katalog makroları kopyalanır ve eski kayıt olarak etiketlenir. Bu, tarihsel değerlerin doğrulanması anlamına gelmez.

## Ek lif referanslari

- Pirinç Pilavı: sade pişmiş beyaz pirinç referansı, 0,4 g/100 g. USDA SR28, NDB 20045.
- Kuru Fasulye (Pişmiş): haşlanmış fasulye referansı, 6,4 g/100 g. USDA SR28, NDB 16028.
- Omlet (Sade): 0 g/100 g. USDA SR28, NDB 01130.
- Kaynak: https://fdc.nal.usda.gov/
- Değerler yaklaşık katalog referanslarıdır. Farklı tariflere doğrudan uygulanmaz.
- Masaüstünde geçmiş öğün kayıtları değiştirilmez.
