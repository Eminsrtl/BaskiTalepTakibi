namespace BaskiTakibi.Model;

public sealed record class SiyahBeyazTarife : BaskiTarifesi
{
    public SiyahBeyazTarife(decimal birimFiyat) : base(birimFiyat)
    {
    }

    public override BaskiTuru Tur => BaskiTuru.SiyahBeyaz;
    public override string Ad => "Siyah-beyaz";
}
