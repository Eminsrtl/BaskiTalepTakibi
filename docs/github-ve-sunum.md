# GitHub görev planı ve sunum

## GitHub görevleri

Bu tablo, GitHub'da açılacak görev başlıklarını ve kabul ölçütlerini içerir. Sorumlu proje sahibi G38 öğrencisidir.

| Görev başlığı | Önerilen dal | Hedef | Kabul ölçütü |
|---|---|---|---|
| SQL şemasını hedef veritabanında doğrula | `feature/sql-sema` | 12. hafta | Boş veritabanında iki tablo ve başlangıç tarifeleri kurulur. |
| Veritabanı bağlantısını tamamla | `feature/sql-baglanti` | 12. hafta | Bölüm sunucusuna bağlanan uygulama tarifeleri ve talepleri okuyup kaydedebilir. |
| Kalıcı kayıt ve teslim senaryolarını doğrula | `test/sql-senaryolari` | 12. hafta | Kayıtlar yeniden başlatma sonrası görünür ve ikinci teslim reddedilir. Sonuçlar belgelere işlenir. |
| Kurulum belgesini ve sunumu güncelle | `docs/teslim-hazirligi` | 13. hafta | README ve şemalar çalışan bağlantıyı yansıtır. Sunumdaki senaryolar uçtan uca çalıştırılır. |
| Teslim sürümünü etiketle | `docs/teslim-surumu` | 13. hafta | Çalışan sürümün etiketi ve commit kimliği, ilgili issue ve PR bağlantılarıyla kaydedilir. |

Her iş için issue açılır ve panoda **Yapılacak → Devam ediyor → Kontrolde → Tamamlandı** akışı izlenir. Dal güncel `main` üzerinden açılır. Pull request açıklamasına ilgili issue, yapılan değişiklik ve denenen senaryo yazılır. Bireysel projede yapılan kontrol PR'da belirtilir.

Özel depo kullanıldığında öğretim elemanının GitHub hesabına hem depoya hem de Projects panosuna erişim verilir. Depo ve pano bağlantıları teslim sırasında paylaşılır.

## Canlı sunum sırası

1. **Ücreti göster.** Başlangıç tarifeleriyle 12 sayfa ve 2 kopya gir. Siyah-beyaz için **36,00 TL**, renkli için **72,00 TL** çıktığını göster ve iki talebi kaydet. İki tarifede de aynı `TutarHesapla()` çağrısının kullanıldığını açıkla.
2. **Hatalı girdiyi dene.** Kopya sayısını sıfır yapıp kaydetmeyi dene. Uyarıyı ve satır sayısının değişmediğini göster. Kopya sayısını tekrar 2 yap.
3. **Teslim kuralını göster.** Siyah-beyaz satırı seç, **Hazır işaretle** ve **Teslim et** düğmelerini kullan. Teslim tarihi görününce **Teslim et** düğmesine tekrar bas ve uyarıyı göster. Kodda `BaskiTalebi.TeslimEt()` metodunu aç.
4. **Eski fiyatın nasıl korunduğunu göster.** Siyah-beyaz tarifeyi **2,00 TL** yap. Önceki **36,00 TL** tutarındaki kaydı göster ve aynı ölçülerle **48,00 TL** tutarında yeni talep aç. `BaskiTalebi.UygulananTarife` özelliğini ve sınıf şemasındaki bire-çok ilişkiyi aç. Aynı tarifenin birden çok talepte kullanılabildiğini ve fiyat güncellenince eski taleplerin kendi tarife nesnelerini koruduğunu anlat.
5. **Kalıcı kaydı göster.** Uygulamayı kapat, aynı MySQL veritabanına tekrar bağlan ve teslim edilen talebin tutarını, durumunu ve teslim tarihini kontrol et. Denemede değiştirdiğin tarifeyi önceki değerine döndür.

## Sunumda kodu izleme

**Talebi kaydet** düğmesi `TalepFormu.TalebiKaydet()` metodunu çağırır. `BaskiServisi.TalepOlustur()` güncel tarifeyi okur ve önizlemedeki fiyatla karşılaştırır. `BaskiTalebi` toplamı hesaplar. `MySqlBaskiDeposu.TalepEkle()` talebi parametreli bir INSERT sorgusuyla kaydeder.

İkinci teslim denemesinde `BaskiTalebi.TeslimEt()` mevcut durumu kontrol eder ve işlemi reddeder. Veri erişim katmanı da güncellemeyi yalnızca beklenen durum hâlâ geçerliyse uygular. Böylece iki ekran aynı talebi seçse bile ilk teslim tarihi korunur.
