-- phpMyAdmin'de bölümün atadığı veritabanını seçerek çalıştırın.
CREATE TABLE IF NOT EXISTS BaskiTarifesi
(
    BaskiTuru TINYINT UNSIGNED NOT NULL,
    BirimFiyat DECIMAL(28, 8) NOT NULL,
    PRIMARY KEY (BaskiTuru),
    CONSTRAINT CK_BaskiTarifesi_Tur CHECK (BaskiTuru IN (0, 1)),
    CONSTRAINT CK_BaskiTarifesi_Fiyat CHECK (BirimFiyat > 0)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS BaskiTalebi
(
    Id CHAR(36) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,
    Sira BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
    BaskiTuru TINYINT UNSIGNED NOT NULL,
    SayfaSayisi INT NOT NULL,
    KopyaSayisi INT NOT NULL,
    UygulananBirimFiyat DECIMAL(28, 8) NOT NULL,
    Durum TINYINT UNSIGNED NOT NULL,
    TeslimTarihi DATETIME(6) NULL COMMENT 'UTC',
    PRIMARY KEY (Id),
    UNIQUE KEY UQ_BaskiTalebi_Sira (Sira),
    CONSTRAINT FK_BaskiTalebi_Tarife FOREIGN KEY (BaskiTuru) REFERENCES BaskiTarifesi (BaskiTuru),
    CONSTRAINT CK_BaskiTalebi_Sayfa CHECK (SayfaSayisi > 0),
    CONSTRAINT CK_BaskiTalebi_Kopya CHECK (KopyaSayisi > 0),
    CONSTRAINT CK_BaskiTalebi_Fiyat CHECK (UygulananBirimFiyat > 0),
    CONSTRAINT CK_BaskiTalebi_Teslim CHECK
    (
        (Durum IN (0, 1) AND TeslimTarihi IS NULL)
        OR (Durum = 2 AND TeslimTarihi IS NOT NULL)
    )
) ENGINE=InnoDB;
