# Baskı ve Çoğaltma Talep Takibi

Nesne Yönelimli Programlama dönem projesi. Baskı birimi çalışanı, siyah-beyaz ve renkli baskı taleplerini kaydeder, ücreti hesaplar ve hazırlıktan teslimata kadar takip eder.

| Proje | Bilgi |
|---|---|
| Grup | G38 |
| Proje türü | Bireysel |
| Görev panosu | [G38 GitHub Projects](https://github.com/users/Eminsrtl/projects/1) |
| Teknolojiler | C#, .NET 10, Windows Forms, MySQL 8.0.46, MySqlConnector 2.6.1 ve Visual Studio Community 2026 |

## Çalıştırma

1. Windows'ta Visual Studio'nun **.NET masaüstü geliştirme** bileşeni ve .NET 10 SDK kurulu olmalıdır.
2. [BaskiTalepTakibi.sln](BaskiTalepTakibi.sln) çözümünü açın.
3. Gerekirse `BaskiTakibi.WinForms` projesini başlangıç projesi olarak seçin ve **F5**'e basın.
4. Okul ağına bağlanın. Kampüs dışındaysanız okul VPN'ini açın. **Sunucu** ve **Port** alanlarına okulun bağlantı rehberindeki MySQL bilgilerini girin.
5. Size verilen kullanıcı adını yazın. Otomatik doldurulan veritabanı adını kontrol edin. MySQL parolanızı girip **Bağlan** düğmesine basın.
6. İlk kurulum sorusu çıkarsa kendi veritabanınızın adını kontrol edip **Evet** seçeneğini seçin. Uygulama eksik tabloları ve başlangıç tarifelerini oluşturur.

Örnek ayar için kullanıcı adı `ornek` ise veritabanı alanına `db_ornek` yazılır. Veritabanı adınız farklıysa alanı düzenleyin.

**Bellekte dene** seçeneğinde fiyatlar ve talepler uygulama kapanınca silinir. MySQL oturumunda kayıtlar kalıcıdır. **Yenile** düğmesi güncel tarifeleri ve talepleri okur.

## Kullanım

1. Baskı türünü, sayfa sayısını ve kopya sayısını seçin. Ekranda birim fiyat ve toplam tutar görünür.
2. **Talebi kaydet** ile listeye yeni bir kayıt ekleyin. Kayıt **Hazırlanıyor** olarak açılır.
3. Satırı seçip **Hazır işaretle** ve ardından **Teslim et** düğmelerini kullanın. Teslim tarihi kayda işlenir. **Yalnızca bekleyenler** hazırlanan ve hazır talepleri gösterir.
4. **Tarifeleri düzenle** ekranından iki baskı türünün sayfa başı fiyatını değiştirin. Yeni fiyat yeni taleplerde uygulanır. Eski kayıtlar kendi birim fiyatını ve tutarını korur.

## MySQL kurulumu

Visual Studio, MySqlConnector paketini NuGet üzerinden yükler. Uygulama parolayı oturum süresince bellekte tutar. İlk kurulum için tablo oluşturma ve kayıt ekleme yetkisi gerekir. Günlük kullanımda okuma, ekleme ve güncelleme yetkileri kullanılır.

Uygulamanın kullandığı [tablo betiği](database/01-sema.sql) ve [başlangıç tarifeleri](database/02-ornek-tarifeler.sql) proje içinde yer alır. phpMyAdmin'de kendi veritabanınızı seçerek `BaskiTarifesi` ve `BaskiTalebi` tablolarını inceleyebilirsiniz.

phpMyAdmin'de okunaklı bir liste için [talep özeti](database/03-talep-ozeti.sql) dosyasını kendi veritabanınıza bir kez içe aktarın. Bu adım `CREATE VIEW` yetkisi gerektirir. Ardından `BaskiTalepOzeti` görünümünü açın. Fiyatlar iki ondalık basamakla gösterilir. Hesaplamada talebin kayıtlı birim fiyatı kullanılır.

- [G38 proje raporu (PDF)](docs/Proje_Raporu.pdf)
- [Uygulama tanıtım videosu (MP4, 1 dakika 12 saniye)](docs/Proje_Tanitim.mp4)
- [Kapsam ve test senaryoları](docs/kapsam-ve-senaryolar.md)
- [Sınıf ve veri modeli şemaları](docs/tasarim.md)
- [UML sınıf diyagramı](docs/BaskiTalepTakibi-UML.pdf)
- [GitHub görevleri ve sunum provası](docs/github-ve-sunum.md)
