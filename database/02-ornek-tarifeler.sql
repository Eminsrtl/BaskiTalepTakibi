-- 0 siyah-beyaz, 1 renkli. Betik tekrar çalışırsa kayıtlı fiyatlar korunur.
INSERT INTO BaskiTarifesi (BaskiTuru, BirimFiyat)
VALUES (0, 1.50), (1, 3.00)
ON DUPLICATE KEY UPDATE BaskiTuru = BaskiTarifesi.BaskiTuru;
