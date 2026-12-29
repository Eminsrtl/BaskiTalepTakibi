namespace BaskiTakibi.Model;

public sealed record class RenkliTarife : BaskiTarifesi
{
    public RenkliTarife(decimal birimFiyat) : base(birimFiyat)
    {
    }

    public override BaskiTuru Tur => BaskiTuru.Renkli;
    public override string Ad => "Renkli";
}
