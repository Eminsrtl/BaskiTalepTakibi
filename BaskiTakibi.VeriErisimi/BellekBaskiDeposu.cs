using BaskiTakibi.IsMantigi;
using BaskiTakibi.Model;

namespace BaskiTakibi.VeriErisimi;

public sealed class BellekBaskiDeposu : IBaskiDeposu
{
    private IReadOnlyList<BaskiTarifesi> _tarifeler = Array.AsReadOnly<BaskiTarifesi>(
        [new SiyahBeyazTarife(1.50m), new RenkliTarife(3.00m)]);

    private readonly List<BaskiTalebi> _talepler = [];
    private readonly object _kilit = new();

    public IReadOnlyList<BaskiTarifesi> TarifeleriListele()
    {
        lock (_kilit)
        {
            return _tarifeler;
        }
    }

    public void TarifeleriGuncelle(IReadOnlyList<BaskiTarifesi> tarifeler)
    {
        var guncelTarifeler = Array.AsReadOnly(tarifeler.ToArray());
        lock (_kilit)
        {
            _tarifeler = guncelTarifeler;
        }
    }

    public void TalepEkle(BaskiTalebi talep)
    {
        lock (_kilit)
        {
            _talepler.Add(talep);
        }
    }

    public IReadOnlyList<BaskiTalebi> TalepleriListele()
    {
        lock (_kilit)
        {
            return _talepler.ToArray();
        }
    }

    public BaskiTalebi? TalepBul(Guid talepId)
    {
        lock (_kilit)
        {
            return _talepler.Find(talep => talep.Id == talepId);
        }
    }

    public bool TalepGuncelle(BaskiTalebi talep, TalepDurumu beklenenDurum)
    {
        lock (_kilit)
        {
            int sira = _talepler.FindIndex(kayit => kayit.Id == talep.Id && kayit.Durum == beklenenDurum);
            if (sira < 0)
            {
                return false;
            }

            _talepler[sira] = talep;
            return true;
        }
    }
}
