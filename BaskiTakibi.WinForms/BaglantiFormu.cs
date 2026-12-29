using System.Data.Common;
using BaskiTakibi.IsMantigi;
using BaskiTakibi.VeriErisimi;

namespace BaskiTakibi.WinForms;

internal sealed class BaglantiFormu : Form
{
    private readonly TextBox _sunucu = new() { Text = "172.21.54.250" };
    private readonly TextBox _port = new() { Text = "30306" };
    private readonly TextBox _kullanici = new();
    private readonly TextBox _veritabani = new();
    private readonly TextBox _parola = new() { UseSystemPasswordChar = true };
    private readonly Label _bildirim = new() { ForeColor = Color.Firebrick, Dock = DockStyle.Fill };

    public TalepFormu? AnaForm { get; private set; }

    public BaglantiFormu()
    {
        Text = "Baskı Takibi | MySQL bağlantısı";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(440, 314);
        var alanlar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 7, Padding = new Padding(16)
        };
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126));
        alanlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AlanEkle(alanlar, 0, "Sunucu", _sunucu);
        AlanEkle(alanlar, 1, "Port", _port);
        AlanEkle(alanlar, 2, "Kullanıcı adı", _kullanici);
        AlanEkle(alanlar, 3, "Veritabanı", _veritabani);
        AlanEkle(alanlar, 4, "MySQL parolası", _parola);
        _kullanici.TextChanged += (_, _) => _veritabani.Text = "db_" + _kullanici.Text.Trim();

        alanlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        alanlar.Controls.Add(_bildirim, 0, 5);
        alanlar.SetColumnSpan(_bildirim, 2);
        var baglan = new Button { Text = "Bağlan", Width = 110, Height = 32 };
        var dene = new Button { Text = "Bellekte dene", Width = 126, Height = 32 };
        baglan.Click += Baglan;
        dene.Click += (_, _) => AnaFormuHazirla(new BellekBaskiDeposu(), "Deneme | Kayıtlar geçici");
        var dugmeler = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        dugmeler.Controls.AddRange([baglan, dene]);
        alanlar.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        alanlar.Controls.Add(dugmeler, 0, 6);
        alanlar.SetColumnSpan(dugmeler, 2);
        Controls.Add(alanlar);
        AcceptButton = baglan;
        ActiveControl = _kullanici;
    }

    private static void AlanEkle(TableLayoutPanel panel, int satir, string baslik, TextBox kutu)
    {
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        panel.Controls.Add(new Label { Text = baslik, AutoSize = true, Anchor = AnchorStyles.Left }, 0, satir);
        kutu.AccessibleName = baslik;
        kutu.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        panel.Controls.Add(kutu, 1, satir);
    }

    private void Baglan(object? sender, EventArgs e)
    {
        string sunucu = _sunucu.Text.Trim();
        string kullanici = _kullanici.Text.Trim();
        string veritabani = _veritabani.Text.Trim();
        if (sunucu.Length == 0 || kullanici.Length == 0 || veritabani.Length == 0 || _parola.Text.Length == 0
            || !ushort.TryParse(_port.Text, out ushort port) || port == 0)
        {
            _bildirim.Text = "Tüm alanları doldurun ve port numarasını kontrol edin.";
            return;
        }

        _bildirim.Text = "";
        UseWaitCursor = true;
        try
        {
            var depo = new MySqlBaskiDeposu(sunucu, port, veritabani, kullanici, _parola.Text);
            if (depo.KurulumGerekli())
            {
                var cevap = MessageBox.Show(this,
                    $"{veritabani} veritabanında eksik baskı tabloları veya tarifeler var. " +
                    "BaskiTarifesi ve BaskiTalebi tabloları ile eksik başlangıç fiyatları oluşturulsun mu?",
                    "İlk kurulum", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
                if (cevap != DialogResult.Yes)
                {
                    return;
                }
                depo.KurulumuYap();
            }
            AnaFormuHazirla(depo, $"MySQL | {veritabani}");
        }
        catch (DbException)
        {
            _bildirim.Text = "MySQL işlemi başarısız. Okul ağı veya VPN, kullanıcı bilgileri ve veritabanı izinlerini kontrol edin.";
        }
        catch (Exception hata) when (hata is InvalidDataException or FormatException or ArgumentException or OverflowException)
        {
            _bildirim.Text = "Bağlantı ayarlarını ve baskı tablolarındaki kayıtları kontrol edin.";
        }
        finally
        {
            UseWaitCursor = false;
        }
    }

    private void AnaFormuHazirla(IBaskiDeposu depo, string kaynak)
    {
        AnaForm = new TalepFormu(new BaskiServisi(depo));
        AnaForm.Text += " | " + kaynak;
        _parola.Clear();
        DialogResult = DialogResult.OK;
    }
}
