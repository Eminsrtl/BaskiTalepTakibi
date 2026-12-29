# Sınıf ve veri modeli

## Dört katman

| Proje | Sorumluluk |
|---|---|
| `BaskiTakibi.WinForms` | Girdileri alır, tutarı gösterir, servis üzerinden kayıt ve durum işlemlerini başlatır. |
| `BaskiTakibi.Model` | Baskı talebini, tarifeleri ve geçerli durum geçişlerini tanımlar. |
| `BaskiTakibi.IsMantigi` | Tarifeyi seçer, işlemleri yönetir ve veri erişimini `IBaskiDeposu` üzerinden çağırır. |
| `BaskiTakibi.VeriErisimi` | Tarifeleri ve talepleri `MySqlBaskiDeposu` ile MySQL'de veya `BellekBaskiDeposu` ile geçici olarak bellekte saklar. |

Talep kaydında `TalepFormu` girdileri `BaskiServisi.TalepOlustur()` metoduna iletir. Servis tarifeyi seçer ve modelden bir `BaskiTalebi` oluşturur. Model fiyatı hesaplar ve uygulanan tarifeyi saklar. Servis, kaydı `IBaskiDeposu.TalepEkle()` üzerinden veri erişim katmanına verir. `BaglantiFormu` kullanıcının seçimine göre depoyu oluşturur ve servise verir.

## UML sınıf diyagramı

[Baskı ve Çoğaltma Talep Takibi UML diyagramını PDF olarak aç](BaskiTalepTakibi-UML.pdf)

```mermaid
classDiagram
    direction TB
    BaglantiFormu ..> MySqlBaskiDeposu
    BaglantiFormu ..> BellekBaskiDeposu
    TalepFormu ..> BaskiServisi
    TarifeFormu ..> BaskiServisi
    BaskiServisi --> IBaskiDeposu
    BaskiServisi ..> BaskiTalebi
    IBaskiDeposu <|.. BellekBaskiDeposu
    IBaskiDeposu <|.. MySqlBaskiDeposu
    BellekBaskiDeposu --> "0..*" BaskiTalebi : saklar
    BellekBaskiDeposu --> "2" BaskiTarifesi : saklar
    BaskiTarifesi <|-- SiyahBeyazTarife
    BaskiTarifesi <|-- RenkliTarife
    BaskiTalebi "0..*" --> "1" BaskiTarifesi : uygulanan tarife

    class IBaskiDeposu {
        <<interface>>
        +TarifeleriListele()
        +TarifeleriGuncelle()
        +TalepEkle()
        +TalepleriListele()
        +TalepBul()
        +TalepGuncelle()
    }
    class MySqlBaskiDeposu {
        +KurulumGerekli()
        +KurulumuYap()
    }
    class BaskiTarifesi {
        <<abstract>>
        +Tur
        +Ad
        +BirimFiyat
        +TutarHesapla()
    }
    class BaskiTalebi {
        +Id
        +BaskiTarifesi UygulananTarife
        +UygulananBirimFiyat
        +ToplamTutar
        +Durum
        +TeslimTarihi
        +HazirIsaretle()
        +TeslimEt()
    }
```

| NYP kavramı | Kodda nerede görülür? |
|---|---|
| Sınıf ve nesne | İki baskı talebi aynı tarifeyi kullanabilir. Her `BaskiTalebi` nesnesinin kendi kimliği, sayfa ve kopya adedi ile durumu vardır. |
| Kapsülleme | Durum ve teslim tarihi modelin içinden `HazirIsaretle()` ve `TeslimEt()` ile değişir. Tarifenin birim fiyatı ve talebin `UygulananTarife` özelliği salt okunurdur. |
| Soyutlama | `IBaskiDeposu` servis katmanına okuma ve yazma işlemlerinin sözleşmesini verir. İki depo da aynı arayüzü uygular. |
| Kalıtım ve çok biçimlilik | `SiyahBeyazTarife` ve `RenkliTarife`, `BaskiTarifesi` taban sınıfından türer ve kendi türünü ve adını verir. Servis iki nesneyi de `BaskiTarifesi` üzerinden kullanır. Aynı `TutarHesapla()` çağrısı seçilen nesnenin fiyatını kullanır. |
| Bire-çok ilişki | Her talep tam bir uygulanan tarifeye bağlıdır. Aynı tarife nesnesi birden çok talep tarafından kullanılabilir. Tarife düzenlenince depo yeni bir tarife nesnesi kullanır. Eski talepler kendi tarifesine bağlı kalır. |

## MySQL veri modeli

```mermaid
erDiagram
    BASKI_TARIFESI ||..o{ BASKI_TALEBI : uygulanir
    BASKI_TARIFESI {
        tinyint BaskiTuru PK
        decimal BirimFiyat
    }
    BASKI_TALEBI {
        char Id PK "GUID metni"
        bigint Sira UK
        tinyint BaskiTuru FK
        int SayfaSayisi
        int KopyaSayisi
        decimal UygulananBirimFiyat
        tinyint Durum
        datetime TeslimTarihi "UTC, teslimden önce boş"
    }
```

Her talep `BaskiTuru` üzerinden ilgili tarife satırına bağlanır. Talepte ayrıca `UygulananBirimFiyat` saklanır. Kayıt tekrar okunurken uygulanan tarife nesnesi bu tarihsel birim fiyatla oluşturulur. Böylece eski toplam aynı fiyatla yeniden hesaplanabilir.

Uygulama [tablo betiği](../database/01-sema.sql) ile şemayı oluşturur. Teslim zamanını UTC olarak yazar ve ekranda yerel saatle gösterir. Model fiyatların `DECIMAL(28, 8)` sınırları içinde ve pozitif olmasını denetler. Depo, kayıt işlemlerinde parametreli sorgular kullanır ve iki tarifeyi tek işlemde günceller.

Şema biçimleri için [Mermaid sınıf şeması](https://mermaid.js.org/syntax/classDiagram.html) ve [varlık-ilişki şeması](https://mermaid.js.org/syntax/entityRelationshipDiagram.html) belgeleri kullanıldı.
