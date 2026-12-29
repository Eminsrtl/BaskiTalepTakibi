using BaskiTakibi.Model;

namespace BaskiTakibi.IsMantigi;

public sealed class BaskiServisi(IBaskiDeposu depo)
{
    public IReadOnlyList<BaskiTarifesi> TarifeleriListele() => depo.TarifeleriListele();

    public void TarifeleriGuncelle(decimal siyahBeyazFiyat, decimal renkliFiyat)
    {
        var siyahBeyaz = new SiyahBeyazTarife(siyahBeyazFiyat);
        var renkli = new RenkliTarife(renkliFiyat);
        depo.TarifeleriGuncelle([siyahBeyaz, renkli]);
    }

    public decimal TutarHesapla(BaskiTuru tur, int sayfaSayisi, int kopyaSayisi)
    {
        return TarifeBul(tur).TutarHesapla(sayfaSayisi, kopyaSayisi);
    }

    public Guid TalepOlustur(BaskiTuru tur, int sayfaSayisi, int kopyaSayisi, decimal? beklenenBirimFiyat = null)
    {
        BaskiTarifesi tarife = TarifeBul(tur);
        if (beklenenBirimFiyat.HasValue && tarife.BirimFiyat != beklenenBirimFiyat.Value)
        {
            throw new InvalidOperationException("Tarife değişti. Güncel tutarı kontrol edip tekrar kaydedin.");
        }

        var talep = new BaskiTalebi(tarife, sayfaSayisi, kopyaSayisi);
        depo.TalepEkle(talep);
        return talep.Id;
    }

    public IReadOnlyList<BaskiTalebi> TalepleriListele(bool sadeceBekleyenler = false)
    {
        IReadOnlyList<BaskiTalebi> talepler = depo.TalepleriListele();
        return sadeceBekleyenler
            ? talepler.Where(talep => talep.Durum != TalepDurumu.TeslimEdildi).ToArray()
            : talepler;
    }

    public void HazirIsaretle(Guid talepId) => DurumGuncelle(talepId, talep => talep.HazirIsaretle());

    public void TeslimEt(Guid talepId) => DurumGuncelle(talepId, talep => talep.TeslimEt(DateTimeOffset.Now));

    private void DurumGuncelle(Guid talepId, Func<BaskiTalebi, BaskiTalebi> gecis)
    {
        BaskiTalebi talep = depo.TalepBul(talepId)
            ?? throw new InvalidOperationException("Seçilen talep bulunamadı.");
        BaskiTalebi guncelTalep = gecis(talep);

        if (!depo.TalepGuncelle(guncelTalep, talep.Durum))
        {
            throw new InvalidOperationException("Talebin durumu değişti. Güncel listeyi kontrol edin.");
        }
    }

    private BaskiTarifesi TarifeBul(BaskiTuru tur)
    {
        return depo.TarifeleriListele().FirstOrDefault(tarife => tarife.Tur == tur)
            ?? throw new ArgumentException("Seçilen baskı türü için tarife bulunamadı.", nameof(tur));
    }
}
