# Kapsam ve senaryolar

Baskı birimi çalışanı, ayrı bir tarife ekranından sayfa başı fiyatları düzenler. Ana ekranda sayfa ve kopya sayısına göre ücret hesaplatır, talebi kaydeder ve hazır hâle geldiğinde teslim eder. Bir talebin işlemi teslim tarihi işlenip durumu **Teslim Edildi** olduğunda tamamlanır.

## İş kuralları

- Sayfa ve kopya sayısı pozitif tam sayı, birim fiyat ise sıfırdan büyük olmalıdır.
- Toplam tutar, sayfa sayısı × kopya sayısı × seçilen birim fiyat olarak `decimal` ile hesaplanır. Talep, kayıt sırasında kullanılan birim fiyatı saklar.
- Yeni talep **Hazırlanıyor** durumunda açılır. Durum önce **Hazır**, sonra **Teslim Edildi** olur. Teslim yalnızca bir kez yapılabilir. Teslim tarihi yalnızca teslim edilmiş taleplerde bulunur ve bu taleplerde zorunludur.
- **Yalnızca bekleyenler** seçildiğinde hazırlanmakta olan ve hazır kayıtlar görünür.

## Yerel WinForms ve model kontrolleri

Çözüm .NET 10 SDK ile 0 hata ve 0 uyarıyla derlendi. Bellekte çalışan WinForms akışında 56, giriş doğrulama ve model kurallarında 34 kontrol geçti.

| Deneme | Gözlenen sonuç |
|---|---|
| Siyah-beyaz, 12 sayfa × 2 kopya × 1,50 TL | Önizlemede ve kaydedilen satırda **36,00 TL**. |
| Renkli, 12 sayfa × 2 kopya × 3,00 TL | Önizlemede ve kaydedilen satırda **72,00 TL**. |
| Sayfa veya kopya sayısını sıfır yapma | İlgili alan için uyarı gelir ve yeni satır oluşmaz. |
| Sayfa veya kopya alanına boş, harfli, kesirli, negatif ya da sınırı aşan bir değer girme | İlgili alan için uyarı gelir, toplam önizlemesi temizlenir ve yeni satır oluşmaz. Geçerli bir sayı girildiğinde toplam yeniden hesaplanır. |
| Tarife ekranına sıfır veya negatif fiyat girme | Uyarı gelir ve iki tarife de önceki değerlerini korur. |
| Siyah-beyaz fiyatını 2,00 TL'ye çıkarıp aynı talebi yeniden kaydetme | Eski kayıt **36,00 TL** kalır. Yeni kayıt **48,00 TL** olur. |
| Başlangıçta aynı siyah-beyaz tarifeden iki ayrı talep oluşturma | Bellek deposunda iki talep bir tarife nesnesini paylaşır. Her talep kendi kimliğini, adetlerini ve tutarını taşır. |
| Hazırlanmakta olan talebi teslim etmeye çalışma | Uyarı gelir. Durum ve teslim tarihi değişmez. |
| Hazır talebi iki kez teslim etmeye çalışma | İlk teslim gerçekleşir. İkinci deneme reddedilir ve ilk teslim tarihi korunur. |
| Bekleyenler filtresini açma | Hazırlanan ve hazır kayıtlar görünür. Teslim edilen kayıtlar listeden çıkar. |
| Modelden geçersiz durumlu veya durumuyla teslim tarihi uyuşmayan bir kayıt yükleme | Model kaydı reddeder. Geçerli bir kayıt aynı kimlik, durum, teslim tarihi ve tutarla yüklenir. |

## MySQL bağlantısı

Bu denemeler ayrı bir yerel MySQL 8.0.46 veritabanında yapıldı.

| Deneme | Gözlenen sonuç |
|---|---|
| Betikleri boş bir veritabanında çalıştırma | Tarife ve talep tabloları, aralarındaki ilişki ve iki başlangıç tarifesi oluşur. |
| Tarife değiştirip talep kaydetme ve uygulamayı yeniden başlatma | Tarife, talep, uygulanan birim fiyat, durum ve varsa teslim tarihi korunur. |
| SQL'e bağlı sürümde ikinci teslimi deneme | Aynı talep yeniden teslim edilemez ve kayıtlı teslim tarihi korunur. |
| Giriş ekranından mevcut veritabanına bağlanma | Talep listesi açılır, başlıkta MySQL bağlantısı belirtilir ve parola alanı temizlenir. |

## Okul sunucusunda yeniden açılış testi

İlk talebi MySQL Workbench'te `BaskiTalebi` tablosunda ve `BaskiTalepOzeti` görünümünde kontrol ettik. İkinci talebi tanıtım videosunda kaydedip teslim ettik. WinForms uygulamasını ayrı bir pencerede yeniden başlatıp okulun MySQL sunucusuna tekrar bağlandık. İki oturumdaki kayıtlar eşleşti.

| Örnek | Baskı | Sayfa | Kopya | Birim fiyat | Toplam | Durum | Teslim tarihi (yerel saat) |
|---|---|---:|---:|---:|---:|---|---|
| İlk talep | Siyah-beyaz | 12 | 114 | 1,50 TL | 2.052,00 TL | Teslim edildi | 28.12.2026 16:19 |
| Video | Siyah-beyaz | 19 | 2 | 1,50 TL | 57,00 TL | Teslim edildi | 31.12.2026 15:50 |

**Yalnızca bekleyenler** seçildiğinde 17 satırdan yalnızca hazır durumdaki 78,00 TL tutarlı talep göründü. Filtre kaldırıldığında 17 satır geri geldi. İki örneğin tutarı, durumu ve teslim saati korundu. [Yeniden açılış testi](https://github.com/Eminsrtl/BaskiTalepTakibi/issues/1)

## Bilinen sınırlamalar

- Bağlantı kayıt sırasında kesilirse işlem sonucu belirsiz kalabilir. Talebi yeniden göndermeden önce **Yenile** ile listeyi kontrol edin.
- `BaskiTalepOzeti` fiyatları iki ondalık basamağa yuvarlayarak gösterir. Uygulama hesaplamada kayıttaki birim fiyatı kullanır.

## Kaynaklar

- NYP dönem projesi yönergesi, G38 Baskı ve Çoğaltma Talep Takibi açıklaması ve GitHub teslim ölçütleri.
- Dersin C# WinForms MySQL VPN bağlantı rehberi ve 10. hafta veri erişimi örneği.
- [Sınıf ve veri modeli](tasarim.md) bölümünde kullanılan Mermaid şema belgeleri.
