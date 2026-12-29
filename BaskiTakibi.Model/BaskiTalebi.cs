namespace BaskiTakibi.Model;

public sealed record BaskiTalebi
{
    public BaskiTalebi(BaskiTarifesi tarife, int sayfaSayisi, int kopyaSayisi)
    {
        ArgumentNullException.ThrowIfNull(tarife);

        ToplamTutar = tarife.TutarHesapla(sayfaSayisi, kopyaSayisi);
        UygulananTarife = tarife;
        SayfaSayisi = sayfaSayisi;
        KopyaSayisi = kopyaSayisi;
    }

    public Guid Id { get; private init; } = Guid.NewGuid();
    public BaskiTarifesi UygulananTarife { get; }
    public BaskiTuru Tur => UygulananTarife.Tur;
    public string TurAdi => UygulananTarife.Ad;
    public int SayfaSayisi { get; }
    public int KopyaSayisi { get; }
    public decimal UygulananBirimFiyat => UygulananTarife.BirimFiyat;
    public decimal ToplamTutar { get; }
    public TalepDurumu Durum { get; private init; } = TalepDurumu.Hazirlaniyor;
    public DateTimeOffset? TeslimTarihi { get; private init; }

    public static BaskiTalebi KayittanOlustur(Guid id, BaskiTarifesi tarife, int sayfaSayisi, int kopyaSayisi,
        TalepDurumu durum, DateTimeOffset? teslimTarihi)
    {
        if (!Enum.IsDefined(durum))
        {
            throw new ArgumentOutOfRangeException(nameof(durum), "Kayıtta geçersiz talep durumu var.");
        }

        if ((durum == TalepDurumu.TeslimEdildi) != teslimTarihi.HasValue)
        {
            throw new ArgumentException("Teslim tarihi yalnızca teslim edilmiş taleplerde bulunmalı ve bu taleplerde zorunludur.",
                nameof(teslimTarihi));
        }

        return new BaskiTalebi(tarife, sayfaSayisi, kopyaSayisi)
        {
            Id = id,
            Durum = durum,
            TeslimTarihi = teslimTarihi
        };
    }

    public BaskiTalebi HazirIsaretle()
    {
        if (Durum != TalepDurumu.Hazirlaniyor)
        {
            throw new InvalidOperationException("Yalnızca hazırlanan talepler hazır olarak işaretlenebilir.");
        }

        return this with { Durum = TalepDurumu.Hazir };
    }

    public BaskiTalebi TeslimEt(DateTimeOffset teslimTarihi)
    {
        if (Durum == TalepDurumu.TeslimEdildi)
        {
            throw new InvalidOperationException("Bu talep zaten teslim edildi.");
        }

        if (Durum != TalepDurumu.Hazir)
        {
            throw new InvalidOperationException("Yalnızca hazır durumdaki talepler teslim edilebilir.");
        }

        return this with { Durum = TalepDurumu.TeslimEdildi, TeslimTarihi = teslimTarihi };
    }
}
