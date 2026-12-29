-- Kendi veritabanınızda bir kez çalıştırın. Görünüm, güncel talepleri listeler.
CREATE SQL SECURITY INVOKER VIEW BaskiTalepOzeti AS
SELECT
    Sira AS TalepNo,
    CASE BaskiTuru
        WHEN 0 THEN 'Siyah-beyaz'
        WHEN 1 THEN 'Renkli'
    END AS Baski,
    SayfaSayisi AS Sayfa,
    KopyaSayisi AS Kopya,
    CONCAT(FORMAT(UygulananBirimFiyat, 2, 'tr_TR'), ' TL') AS BirimFiyat,
    CONCAT(FORMAT(SayfaSayisi * KopyaSayisi * UygulananBirimFiyat, 2, 'tr_TR'), ' TL') AS Toplam,
    CASE Durum
        WHEN 0 THEN 'Hazırlanıyor'
        WHEN 1 THEN 'Hazır'
        WHEN 2 THEN 'Teslim edildi'
    END AS Durum,
    TeslimTarihi AS TeslimTarihiUTC
FROM BaskiTalebi;
