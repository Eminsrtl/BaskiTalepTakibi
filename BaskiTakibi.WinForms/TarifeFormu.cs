using System.Data.Common;
using System.Globalization;
using BaskiTakibi.IsMantigi;
using BaskiTakibi.Model;

namespace BaskiTakibi.WinForms;

internal sealed class TarifeFormu : Form
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private const NumberStyles FiyatBicimi = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
    private readonly BaskiServisi _servis;
    private readonly TextBox _siyahBeyazFiyat;
    private readonly TextBox _renkliFiyat;
    private readonly Label _bildirim;

    public TarifeFormu(BaskiServisi servis)
    {
        _servis = servis;
        IReadOnlyList<BaskiTarifesi> tarifeler = servis.TarifeleriListele();

        _siyahBeyazFiyat = new TextBox
        {
            Name = "siyahBeyazFiyat",
            AccessibleName = "Siyah-beyaz sayfa fiyatı",
            Location = new Point(20, 39), Width = 344, TabIndex = 1,
            Text = FiyatYaz(tarifeler.Single(tarife => tarife.Tur == BaskiTuru.SiyahBeyaz).BirimFiyat)
        };
        _renkliFiyat = new TextBox
        {
            Name = "renkliFiyat",
            AccessibleName = "Renkli sayfa fiyatı",
            Location = new Point(20, 101), Width = 344, TabIndex = 3,
            Text = FiyatYaz(tarifeler.Single(tarife => tarife.Tur == BaskiTuru.Renkli).BirimFiyat)
        };
        var siyahBeyazEtiketi = new Label
        {
            AutoSize = true, Location = new Point(20, 18), TabIndex = 0, Text = "&Siyah-beyaz (TL / sayfa)"
        };
        var renkliEtiketi = new Label
        {
            AutoSize = true, Location = new Point(20, 80), TabIndex = 2, Text = "&Renkli (TL / sayfa)"
        };
        _bildirim = new Label
        {
            Name = "tarifeBildirimi", Location = new Point(20, 133), Size = new Size(344, 34),
            ForeColor = Color.Firebrick
        };
        var vazgec = new Button
        {
            Name = "tarifeVazgec", Location = new Point(176, 176), Size = new Size(88, 30),
            TabIndex = 4, Text = "Vazgeç", DialogResult = DialogResult.Cancel
        };
        var kaydet = new Button
        {
            Name = "tarifeKaydet", Location = new Point(276, 176), Size = new Size(88, 30),
            TabIndex = 5, Text = "Kaydet"
        };

        kaydet.Click += Kaydet;
        _siyahBeyazFiyat.TextChanged += (_, _) => _bildirim.Text = "";
        _renkliFiyat.TextChanged += (_, _) => _bildirim.Text = "";
        AcceptButton = kaydet;
        CancelButton = vazgec;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(384, 226);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;
        Name = "TarifeFormu";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Tarifeleri düzenle";
        Controls.AddRange([siyahBeyazEtiketi, _siyahBeyazFiyat, renkliEtiketi, _renkliFiyat,
            _bildirim, vazgec, kaydet]);
    }

    private void Kaydet(object? sender, EventArgs e)
    {
        if (!FiyatOku(_siyahBeyazFiyat, "Siyah-beyaz", out decimal siyahBeyaz)
            || !FiyatOku(_renkliFiyat, "Renkli", out decimal renkli))
        {
            return;
        }

        try
        {
            _servis.TarifeleriGuncelle(siyahBeyaz, renkli);
            DialogResult = DialogResult.OK;
        }
        catch (ArgumentOutOfRangeException)
        {
            _bildirim.Text = "Fiyatın tam kısmı en fazla 20, virgülden sonrası en fazla 8 basamak olmalı.";
        }
        catch (Exception hata) when (hata is DbException or InvalidDataException)
        {
            _bildirim.Text = "Tarifeler doğrulanamadı. Bağlantıyı ve güncel fiyatları kontrol edin.";
        }
    }

    private bool FiyatOku(TextBox kutu, string tur, out decimal fiyat)
    {
        if (decimal.TryParse(kutu.Text.Trim(), FiyatBicimi, Turkce, out fiyat) && fiyat > 0)
        {
            return true;
        }

        _bildirim.Text = $"{tur} için sıfırdan büyük bir fiyat girin (ör. 1,50).";
        kutu.Focus();
        kutu.SelectAll();
        return false;
    }

    private static string FiyatYaz(decimal fiyat) => fiyat.ToString("0.00##########################", Turkce);
}
