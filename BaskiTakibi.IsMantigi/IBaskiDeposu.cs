using BaskiTakibi.Model;

namespace BaskiTakibi.IsMantigi;

public interface IBaskiDeposu
{
    IReadOnlyList<BaskiTarifesi> TarifeleriListele();
    void TarifeleriGuncelle(IReadOnlyList<BaskiTarifesi> tarifeler);
    void TalepEkle(BaskiTalebi talep);
    IReadOnlyList<BaskiTalebi> TalepleriListele();
    BaskiTalebi? TalepBul(Guid talepId);
    bool TalepGuncelle(BaskiTalebi talep, TalepDurumu beklenenDurum);
}
