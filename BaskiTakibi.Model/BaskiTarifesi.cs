namespace BaskiTakibi.Model;

public abstract record class BaskiTarifesi
{
    protected BaskiTarifesi(decimal birimFiyat)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(birimFiyat);
        if (birimFiyat >= 100_000_000_000_000_000_000m || decimal.Round(birimFiyat, 8) != birimFiyat)
        {
            throw new ArgumentOutOfRangeException(nameof(birimFiyat), "Fiyat MySQL DECIMAL(28, 8) sınırını aşıyor.");
        }
        BirimFiyat = birimFiyat;
    }

    public abstract BaskiTuru Tur { get; }
    public abstract string Ad { get; }
    public decimal BirimFiyat { get; }

    public decimal TutarHesapla(int sayfaSayisi, int kopyaSayisi)
    {
        if (sayfaSayisi <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sayfaSayisi), "Sayfa sayısı sıfırdan büyük olmalıdır.");
        }

        if (kopyaSayisi <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(kopyaSayisi), "Kopya sayısı sıfırdan büyük olmalıdır.");
        }

        return (decimal)sayfaSayisi * kopyaSayisi * BirimFiyat;
    }
}
