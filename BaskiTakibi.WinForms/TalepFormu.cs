using System.Data.Common;
using System.Globalization;
using BaskiTakibi.IsMantigi;
using BaskiTakibi.Model;

namespace BaskiTakibi.WinForms;

public partial class TalepFormu : Form
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private const string TutarSiniriMesaji = "Toplam tutar çok büyük. Sayfa veya kopya sayısını azaltın.";
    private readonly BaskiServisi _servis;

    public TalepFormu(BaskiServisi servis)
    {
        _servis = servis;
        InitializeComponent();

        tarifeSecimi.DisplayMember = nameof(BaskiTarifesi.Ad);
        tarifeSecimi.ValueMember = nameof(BaskiTarifesi.Tur);
        TarifeleriYukle();
        tarifeSecimi.SelectedIndexChanged += GirdiDegisti;
        sayfaSayisi.TextChanged += GirdiDegisti;
        kopyaSayisi.TextChanged += GirdiDegisti;
        kaydetDugmesi.Click += TalebiKaydet;
        tarifeDugmesi.Click += TarifeleriDuzenle;
        yenileDugmesi.Click += (_, _) => VerileriYenile();
        hazirDugmesi.Click += (_, _) => SeciliTalebiGuncelle(_servis.HazirIsaretle, "Talep hazır olarak işaretlendi.");
        teslimDugmesi.Click += (_, _) => SeciliTalebiGuncelle(_servis.TeslimEt, "Talep teslim edildi.");
        bekleyenFiltresi.CheckedChanged += (_, _) => VerileriYenile();
        talepListesi.SelectionChanged += (_, _) => DurumDugmeleriniGuncelle();

        OnizlemeyiGuncelle();
        ListeyiGuncelle();
    }

    private void GirdiDegisti(object? sender, EventArgs e)
    {
        bildirim.Text = "";
        OnizlemeyiGuncelle();
    }

    private void TarifeleriYukle()
    {
        var seciliTarife = tarifeSecimi.SelectedItem as BaskiTarifesi;
        tarifeSecimi.DataSource = _servis.TarifeleriListele().ToArray();
        if (seciliTarife is not null)
        {
            tarifeSecimi.SelectedValue = seciliTarife.Tur;
        }
    }

    private void TarifeleriDuzenle(object? sender, EventArgs e)
    {
        try
        {
            using var form = new TarifeFormu(_servis);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                VerileriYenile(basariMesaji: "Tarifeler güncellendi.");
            }
        }
        catch (Exception hata) when (hata is DbException or InvalidDataException)
        {
            Bildir("Tarifeler okunamadı. Bağlantıyı kontrol edip Yenile’ye basın.", hataVar: true);
        }
    }

    private void OnizlemeyiGuncelle()
    {
        if (tarifeSecimi.SelectedItem is not BaskiTarifesi tarife)
        {
            return;
        }

        birimFiyatSonucu.Text = ParaYaz(tarife.BirimFiyat);
        toplamSonucu.Text = "—";

        if (!AdetleriOku(out int sayfa, out int kopya))
        {
            return;
        }

        try
        {
            decimal tutar = tarife.TutarHesapla(sayfa, kopya);
            toplamSonucu.Text = ParaYaz(tutar);
        }
        catch (OverflowException)
        {
            Bildir(TutarSiniriMesaji, hataVar: true);
        }
    }

    private void TalebiKaydet(object? sender, EventArgs e)
    {
        if (tarifeSecimi.SelectedItem is not BaskiTarifesi tarife || !AdetleriOku(out int sayfa, out int kopya))
        {
            return;
        }

        try
        {
            Guid talepId = _servis.TalepOlustur(tarife.Tur, sayfa, kopya, tarife.BirimFiyat);
            VerileriYenile(talepId, "Talep kaydedildi.");
        }
        catch (InvalidOperationException hata)
        {
            VerileriYenile(hataMesaji: hata.Message);
        }
        catch (Exception hata) when (hata is DbException or InvalidDataException)
        {
            Bildir("Kayıt doğrulanamadı. Tekrar kaydetmeden önce Yenile’ye basın.", hataVar: true);
        }
        catch (OverflowException)
        {
            Bildir(TutarSiniriMesaji, hataVar: true);
        }
    }

    private void SeciliTalebiGuncelle(Action<Guid> islem, string basariMesaji)
    {
        if (SeciliTalepId() is not Guid talepId)
        {
            return;
        }

        try
        {
            islem(talepId);
            VerileriYenile(talepId, basariMesaji);
        }
        catch (InvalidOperationException hata)
        {
            VerileriYenile(talepId, hataMesaji: hata.Message);
        }
        catch (Exception hata) when (hata is DbException or InvalidDataException)
        {
            Bildir("Durum güncellemesi doğrulanamadı. Yenile’ye basıp kaydı kontrol edin.", hataVar: true);
        }
    }

    private void VerileriYenile(Guid? talepId = null, string? basariMesaji = null, string? hataMesaji = null)
    {
        try
        {
            TarifeleriYukle();
            ListeyiGuncelle(talepId);
            bildirim.Text = "";
            OnizlemeyiGuncelle();
            if (hataMesaji is not null || basariMesaji is not null)
            {
                Bildir(hataMesaji ?? basariMesaji!, hataVar: hataMesaji is not null);
            }
        }
        catch (Exception hata) when (hata is DbException or InvalidDataException)
        {
            Bildir($"{basariMesaji} Liste yenilenemedi. Bağlantıyı kontrol edip Yenile’ye basın.".Trim(), hataVar: true);
        }
    }

    private void ListeyiGuncelle(Guid? seciliTalepId = null)
    {
        seciliTalepId ??= SeciliTalepId();
        var talepler = _servis.TalepleriListele(bekleyenFiltresi.Checked);
        talepListesi.Rows.Clear();
        DataGridViewRow? secilecekSatir = null;

        foreach (BaskiTalebi talep in talepler)
        {
            string teslimTarihi = talep.TeslimTarihi?.ToLocalTime().ToString("dd.MM.yyyy HH:mm", Turkce) ?? "—";
            int sira = talepListesi.Rows.Add(talep.TurAdi, talep.SayfaSayisi, talep.KopyaSayisi,
                ParaYaz(talep.UygulananBirimFiyat), ParaYaz(talep.ToplamTutar), DurumYaz(talep.Durum), teslimTarihi);
            DataGridViewRow satir = talepListesi.Rows[sira];
            satir.Tag = talep.Id;

            if (talep.Id == seciliTalepId)
            {
                secilecekSatir = satir;
            }
        }

        talepListesi.CurrentCell = secilecekSatir?.Cells[0];
        talepListesi.ClearSelection();
        if (secilecekSatir is not null)
        {
            secilecekSatir.Selected = true;
        }
        DurumDugmeleriniGuncelle();
    }

    private Guid? SeciliTalepId()
    {
        return talepListesi.SelectedRows.Count == 1 && talepListesi.SelectedRows[0].Tag is Guid id
            ? id
            : null;
    }

    private void DurumDugmeleriniGuncelle()
    {
        bool talepSecili = SeciliTalepId().HasValue;
        hazirDugmesi.Enabled = talepSecili;
        teslimDugmesi.Enabled = talepSecili;
    }

    private void Bildir(string mesaj, bool hataVar)
    {
        bildirim.ForeColor = hataVar ? Color.Firebrick : Color.DarkGreen;
        bildirim.Text = mesaj;
    }

    private bool AdetleriOku(out int sayfa, out int kopya)
    {
        bool sayfaGecerli = int.TryParse(sayfaSayisi.Text, NumberStyles.Integer, Turkce, out sayfa) && sayfa > 0;
        bool kopyaGecerli = int.TryParse(kopyaSayisi.Text, NumberStyles.Integer, Turkce, out kopya) && kopya > 0;
        if (sayfaGecerli && kopyaGecerli)
        {
            return true;
        }

        string alan = sayfaGecerli ? "Kopya sayısı" : "Sayfa sayısı";
        Bildir($"{alan} için 1 ile {int.MaxValue.ToString("N0", Turkce)} arasında bir tam sayı girin.", hataVar: true);
        return false;
    }

    private static string ParaYaz(decimal tutar) => $"{tutar.ToString("#,0.00##########################", Turkce)} TL";

    private static string DurumYaz(TalepDurumu durum) => durum switch
    {
        TalepDurumu.Hazirlaniyor => "Hazırlanıyor",
        TalepDurumu.Hazir => "Hazır",
        TalepDurumu.TeslimEdildi => "Teslim Edildi",
        _ => throw new ArgumentOutOfRangeException(nameof(durum))
    };
}
