using BaskiTakibi.IsMantigi;
using BaskiTakibi.Model;
using MySqlConnector;

namespace BaskiTakibi.VeriErisimi;

public sealed class MySqlBaskiDeposu : IBaskiDeposu
{
    private readonly string _baglantiDizesi;

    public MySqlBaskiDeposu(string sunucu, uint port, string veritabani, string kullanici, string parola)
    {
        _baglantiDizesi = new MySqlConnectionStringBuilder
        {
            Server = sunucu,
            Port = port,
            Database = veritabani,
            UserID = kullanici,
            Password = parola,
            SslMode = MySqlSslMode.Preferred,
            DateTimeKind = MySqlDateTimeKind.Utc,
            GuidFormat = MySqlGuidFormat.None,
            ConnectionTimeout = 5,
            DefaultCommandTimeout = 10,
            UseAffectedRows = false
        }.ConnectionString;
    }

    public bool KurulumGerekli()
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = """
            SELECT COUNT(*) FROM information_schema.tables
            WHERE TABLE_SCHEMA = DATABASE() AND TABLE_TYPE = 'BASE TABLE'
              AND TABLE_NAME IN ('BaskiTarifesi', 'BaskiTalebi')
            """;
        if (Convert.ToInt32(komut.ExecuteScalar()) != 2)
        {
            return true;
        }

        komut.CommandText = "SELECT COUNT(*) FROM BaskiTarifesi WHERE BaskiTuru IN (0, 1)";
        return Convert.ToInt32(komut.ExecuteScalar()) != 2;
    }

    public void KurulumuYap()
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        foreach (string dosya in new[] { "01-sema.sql", "02-ornek-tarifeler.sql" })
        {
            using var kaynak = typeof(MySqlBaskiDeposu).Assembly.GetManifestResourceStream(dosya)
                ?? throw new InvalidDataException("Kurulum betiği bulunamadı.");
            using var okuyucu = new StreamReader(kaynak);
            using var komut = new MySqlCommand(okuyucu.ReadToEnd(), baglanti);
            komut.ExecuteNonQuery();
        }
    }

    public IReadOnlyList<BaskiTarifesi> TarifeleriListele()
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        using var komut = new MySqlCommand("SELECT BaskiTuru, BirimFiyat FROM BaskiTarifesi ORDER BY BaskiTuru", baglanti);
        using var okuyucu = komut.ExecuteReader();
        var tarifeler = new List<BaskiTarifesi>();
        while (okuyucu.Read())
        {
            tarifeler.Add(TarifeOku(okuyucu.GetByte(0), okuyucu.GetDecimal(1)));
        }

        if (tarifeler.Count != 2)
        {
            throw new InvalidDataException("Siyah-beyaz ve renkli tarifelerin ikisi de gerekli.");
        }
        return tarifeler;
    }

    public void TarifeleriGuncelle(IReadOnlyList<BaskiTarifesi> tarifeler)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        using var islem = baglanti.BeginTransaction();
        using var komut = new MySqlCommand(
            "UPDATE BaskiTarifesi SET BirimFiyat = @fiyat WHERE BaskiTuru = @tur", baglanti, islem);
        var fiyat = komut.Parameters.Add("@fiyat", MySqlDbType.Decimal);
        var tur = komut.Parameters.Add("@tur", MySqlDbType.UByte);
        foreach (BaskiTarifesi tarife in tarifeler)
        {
            fiyat.Value = tarife.BirimFiyat;
            tur.Value = (byte)tarife.Tur;
            if (komut.ExecuteNonQuery() != 1)
            {
                throw new InvalidDataException("Tarife kaydı bulunamadı. Fiyat değişiklikleri geri alındı.");
            }
        }
        islem.Commit();
    }

    public void TalepEkle(BaskiTalebi talep)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        const string sql = """
            INSERT INTO BaskiTalebi (Id, BaskiTuru, SayfaSayisi, KopyaSayisi, UygulananBirimFiyat, Durum, TeslimTarihi)
            VALUES (@id, @tur, @sayfa, @kopya, @fiyat, @durum, @teslim)
            """;
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@id", talep.Id.ToString("D"));
        komut.Parameters.AddWithValue("@tur", (byte)talep.Tur);
        komut.Parameters.AddWithValue("@sayfa", talep.SayfaSayisi);
        komut.Parameters.AddWithValue("@kopya", talep.KopyaSayisi);
        komut.Parameters.AddWithValue("@fiyat", talep.UygulananBirimFiyat);
        DurumParametreleriniEkle(komut, talep);
        komut.ExecuteNonQuery();
    }

    public IReadOnlyList<BaskiTalebi> TalepleriListele() => TalepleriOku(null);

    public BaskiTalebi? TalepBul(Guid talepId) => TalepleriOku(talepId).SingleOrDefault();

    public bool TalepGuncelle(BaskiTalebi talep, TalepDurumu beklenenDurum)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        const string sql = """
            UPDATE BaskiTalebi SET Durum = @durum, TeslimTarihi = @teslim
            WHERE Id = @id AND Durum = @beklenenDurum
            """;
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@id", talep.Id.ToString("D"));
        komut.Parameters.AddWithValue("@beklenenDurum", (byte)beklenenDurum);
        DurumParametreleriniEkle(komut, talep);
        return komut.ExecuteNonQuery() == 1;
    }

    private List<BaskiTalebi> TalepleriOku(Guid? talepId)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = """
            SELECT Id, BaskiTuru, SayfaSayisi, KopyaSayisi, UygulananBirimFiyat, Durum, TeslimTarihi
            FROM BaskiTalebi
            """;
        if (talepId.HasValue)
        {
            komut.CommandText += " WHERE Id = @id";
            komut.Parameters.AddWithValue("@id", talepId.Value.ToString("D"));
        }
        else
        {
            komut.CommandText += " ORDER BY Sira";
        }

        using var okuyucu = komut.ExecuteReader();
        var talepler = new List<BaskiTalebi>();
        while (okuyucu.Read())
        {
            var tarife = TarifeOku(okuyucu.GetByte(1), okuyucu.GetDecimal(4));
            DateTimeOffset? tarih = okuyucu.IsDBNull(6) ? null : new DateTimeOffset(okuyucu.GetDateTime(6));
            talepler.Add(BaskiTalebi.KayittanOlustur(Guid.ParseExact(okuyucu.GetString(0), "D"),
                tarife, okuyucu.GetInt32(2), okuyucu.GetInt32(3), (TalepDurumu)okuyucu.GetByte(5), tarih));
        }
        return talepler;
    }

    private static BaskiTarifesi TarifeOku(byte tur, decimal fiyat) => (BaskiTuru)tur switch
    {
        BaskiTuru.SiyahBeyaz => new SiyahBeyazTarife(fiyat),
        BaskiTuru.Renkli => new RenkliTarife(fiyat),
        _ => throw new InvalidDataException("Veritabanındaki baskı türü geçersiz.")
    };

    private static void DurumParametreleriniEkle(MySqlCommand komut, BaskiTalebi talep)
    {
        komut.Parameters.AddWithValue("@durum", (byte)talep.Durum);
        komut.Parameters.Add("@teslim", MySqlDbType.DateTime).Value =
            (object?)talep.TeslimTarihi?.UtcDateTime ?? DBNull.Value;
    }
}
