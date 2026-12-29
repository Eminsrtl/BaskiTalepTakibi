# GitHub görev planı ve sunum

## GitHub görevleri

G38 bireysel projesinin görevlerini [GitHub Projects panosunda](https://github.com/users/Eminsrtl/projects/1) Eminsrtl hesabı takip eder.

| Görev başlığı | Önerilen dal | Hedef | Kabul ölçütü |
|---|---|---|---|
| [Okul veritabanındaki talebi yeniden açılışta doğrula](https://github.com/Eminsrtl/BaskiTalepTakibi/issues/1) | `test/okulda-kalici-kayit` | 12. hafta | Talep, tutar, durum ve teslim tarihi yeniden açıldığında korunur. |
| [Pano ve doğrulama sonuçlarını belgele](https://github.com/Eminsrtl/BaskiTalepTakibi/issues/2) | `docs/teslim-hazirligi` | 13. hafta | README üzerinden panoya erişilir. Okul ve yerel test sonuçları belgelenir. [PR #5](https://github.com/Eminsrtl/BaskiTalepTakibi/pull/5) |
| [Canlı sunumu prova et](https://github.com/Eminsrtl/BaskiTalepTakibi/issues/3) | `docs/sunum-provasi` | 13. hafta | İki tarife, sıfır kopya ve ikinci teslim senaryoları gösterilir. |
| [Çalışan sürümü etiketle](https://github.com/Eminsrtl/BaskiTalepTakibi/issues/4) | `docs/teslim-surumu` | 13. hafta | Çalışan sürümün etiketi ve commit kimliği, ilgili issue ve PR bağlantılarıyla kaydedilir. |

Her iş için issue açılır ve panoda **Yapılacak → Devam ediyor → Kontrolde → Tamamlandı** akışı izlenir. Dal güncel `main` üzerinden açılır. Pull request açıklamasına ilgili issue, yapılan değişiklik ve denenen senaryo yazılır. Bireysel projede yapılan kontrol PR'da belirtilir.

Teslimde G38 kodu, [depo](https://github.com/Eminsrtl/BaskiTalepTakibi) ve [pano](https://github.com/users/Eminsrtl/projects/1) bağlantıları paylaşılır. Öğretim elemanının hesabına iki bağlantı için de erişim verilmelidir.

## Canlı sunum sırası

Prova öncesinde güncel tarifeleri kontrol et. Aşağıdaki örnekte siyah-beyaz birim fiyatı 1,50 TL ve renkli birim fiyatı 3,00 TL. Okulda daha önce girilmiş talepler varsa yeni eklenen satırları sayfa ve kopya bilgileriyle ayırt et.

1. **Ücreti göster.** Başlangıç tarifeleriyle 12 sayfa ve 2 kopya gir. Siyah-beyaz için **36,00 TL**, renkli için **72,00 TL** çıktığını göster ve iki talebi kaydet. İki tarifede de aynı `TutarHesapla()` çağrısının kullanıldığını açıkla.
2. **Hatalı girdiyi dene.** Kopya sayısını sıfır yapıp kaydetmeyi dene. Uyarıyı ve satır sayısının değişmediğini göster. Kopya sayısını tekrar 2 yap.
3. **Teslim kuralını göster.** Siyah-beyaz satırı seç, **Hazır işaretle** ve **Teslim et** düğmelerini kullan. Teslim tarihi görününce **Teslim et** düğmesine tekrar bas ve uyarıyı göster. Kodda `BaskiTalebi.TeslimEt()` metodunu aç.
4. **Eski fiyatın nasıl korunduğunu göster.** Siyah-beyaz tarifeyi **2,00 TL** yap. Önceki **36,00 TL** tutarındaki kaydı göster ve aynı ölçülerle **48,00 TL** tutarında yeni talep aç. `BaskiTalebi.UygulananTarife` özelliğini ve sınıf şemasındaki bire-çok ilişkiyi aç. Aynı tarifenin birden çok talepte kullanılabildiğini ve fiyat güncellenince eski taleplerin kendi tarife nesnelerini koruduğunu anlat.
5. **Kalıcı kaydı göster.** Uygulamayı kapat, aynı MySQL veritabanına tekrar bağlan ve teslim edilen talebin tutarını, durumunu ve teslim tarihini kontrol et. Denemede değiştirdiğin tarifeyi önceki değerine döndür.

## Sunumda kodu izleme

**Talebi kaydet** düğmesi `TalepFormu.TalebiKaydet()` metodunu çağırır. `BaskiServisi.TalepOlustur()` güncel tarifeyi okur ve önizlemedeki fiyatla karşılaştırır. `BaskiTalebi` toplamı hesaplar. `MySqlBaskiDeposu.TalepEkle()` talebi parametreli bir INSERT sorgusuyla kaydeder.

İkinci teslim denemesinde `BaskiTalebi.TeslimEt()` mevcut durumu kontrol eder ve işlemi reddeder. Veri erişim katmanı da güncellemeyi yalnızca beklenen durum hâlâ geçerliyse uygular. Böylece iki ekran aynı talebi seçse bile ilk teslim tarihi korunur.
