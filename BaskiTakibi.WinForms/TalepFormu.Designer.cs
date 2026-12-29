namespace BaskiTakibi.WinForms;

partial class TalepFormu
{
    private ComboBox tarifeSecimi = null!;
    private TextBox sayfaSayisi = null!;
    private TextBox kopyaSayisi = null!;
    private Label birimFiyatSonucu = null!;
    private Label toplamSonucu = null!;
    private Label bildirim = null!;
    private Button kaydetDugmesi = null!;
    private Button tarifeDugmesi = null!;
    private Button yenileDugmesi = null!;
    private CheckBox bekleyenFiltresi = null!;
    private Button hazirDugmesi = null!;
    private Button teslimDugmesi = null!;
    private DataGridView talepListesi = null!;

    private void InitializeComponent()
    {
        var turEtiketi = new Label();
        var sayfaEtiketi = new Label();
        var kopyaEtiketi = new Label();
        var birimFiyatEtiketi = new Label();
        var toplamEtiketi = new Label();
        var listeEtiketi = new Label();
        tarifeSecimi = new ComboBox();
        sayfaSayisi = new TextBox();
        kopyaSayisi = new TextBox();
        birimFiyatSonucu = new Label();
        toplamSonucu = new Label();
        kaydetDugmesi = new Button();
        tarifeDugmesi = new Button();
        yenileDugmesi = new Button();
        bildirim = new Label();
        bekleyenFiltresi = new CheckBox();
        hazirDugmesi = new Button();
        teslimDugmesi = new Button();
        talepListesi = new DataGridView();
        var turSutunu = new DataGridViewTextBoxColumn();
        var sayfaSutunu = new DataGridViewTextBoxColumn();
        var kopyaSutunu = new DataGridViewTextBoxColumn();
        var fiyatSutunu = new DataGridViewTextBoxColumn();
        var toplamSutunu = new DataGridViewTextBoxColumn();
        var durumSutunu = new DataGridViewTextBoxColumn();
        var teslimTarihiSutunu = new DataGridViewTextBoxColumn();

        ((System.ComponentModel.ISupportInitialize)talepListesi).BeginInit();
        SuspendLayout();

        turEtiketi.AutoSize = true;
        turEtiketi.Location = new Point(20, 21);
        turEtiketi.TabIndex = 0;
        turEtiketi.Text = "Baskı &türü";

        tarifeSecimi.AccessibleName = "Baskı türü";
        tarifeSecimi.DropDownStyle = ComboBoxStyle.DropDownList;
        tarifeSecimi.Location = new Point(20, 43);
        tarifeSecimi.Name = "tarifeSecimi";
        tarifeSecimi.Size = new Size(174, 23);
        tarifeSecimi.TabIndex = 1;

        sayfaEtiketi.AutoSize = true;
        sayfaEtiketi.Location = new Point(212, 21);
        sayfaEtiketi.TabIndex = 2;
        sayfaEtiketi.Text = "&Sayfa sayısı";

        sayfaSayisi.AccessibleName = "Sayfa sayısı";
        sayfaSayisi.Location = new Point(212, 43);
        sayfaSayisi.Name = "sayfaSayisi";
        sayfaSayisi.Size = new Size(125, 23);
        sayfaSayisi.TabIndex = 3;
        sayfaSayisi.Text = "1";

        kopyaEtiketi.AutoSize = true;
        kopyaEtiketi.Location = new Point(355, 21);
        kopyaEtiketi.TabIndex = 4;
        kopyaEtiketi.Text = "&Kopya sayısı";

        kopyaSayisi.AccessibleName = "Kopya sayısı";
        kopyaSayisi.Location = new Point(355, 43);
        kopyaSayisi.Name = "kopyaSayisi";
        kopyaSayisi.Size = new Size(125, 23);
        kopyaSayisi.TabIndex = 5;
        kopyaSayisi.Text = "1";

        birimFiyatEtiketi.AutoSize = true;
        birimFiyatEtiketi.Location = new Point(20, 87);
        birimFiyatEtiketi.Text = "Birim fiyat";

        birimFiyatSonucu.AutoSize = true;
        birimFiyatSonucu.Location = new Point(20, 109);
        birimFiyatSonucu.Name = "birimFiyatSonucu";

        toplamEtiketi.AutoSize = true;
        toplamEtiketi.Location = new Point(212, 87);
        toplamEtiketi.Text = "Toplam tutar";

        toplamSonucu.AutoSize = true;
        toplamSonucu.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        toplamSonucu.Location = new Point(210, 106);
        toplamSonucu.Name = "toplamSonucu";

        kaydetDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        kaydetDugmesi.Location = new Point(678, 93);
        kaydetDugmesi.Name = "kaydetDugmesi";
        kaydetDugmesi.Size = new Size(132, 34);
        kaydetDugmesi.TabIndex = 7;
        kaydetDugmesi.Text = "Talebi kay&det";
        kaydetDugmesi.UseVisualStyleBackColor = true;

        tarifeDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        tarifeDugmesi.Location = new Point(660, 39);
        tarifeDugmesi.Name = "tarifeDugmesi";
        tarifeDugmesi.Size = new Size(150, 30);
        tarifeDugmesi.TabIndex = 6;
        tarifeDugmesi.Text = "Tarifeleri dü&zenle";
        tarifeDugmesi.UseVisualStyleBackColor = true;

        bildirim.AutoSize = true;
        bildirim.Location = new Point(20, 145);
        bildirim.Name = "bildirim";

        listeEtiketi.AutoSize = true;
        listeEtiketi.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        listeEtiketi.Location = new Point(20, 181);
        listeEtiketi.Text = "Baskı talepleri";

        bekleyenFiltresi.AutoSize = true;
        bekleyenFiltresi.Location = new Point(145, 182);
        bekleyenFiltresi.Name = "bekleyenFiltresi";
        bekleyenFiltresi.TabIndex = 8;
        bekleyenFiltresi.Text = "Yalnızca &bekleyenler";
        bekleyenFiltresi.UseVisualStyleBackColor = true;

        yenileDugmesi.Location = new Point(294, 175);
        yenileDugmesi.Name = "yenileDugmesi";
        yenileDugmesi.Size = new Size(88, 29);
        yenileDugmesi.TabIndex = 9;
        yenileDugmesi.Text = "&Yenile";
        yenileDugmesi.UseVisualStyleBackColor = true;

        hazirDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        hazirDugmesi.Location = new Point(539, 175);
        hazirDugmesi.Name = "hazirDugmesi";
        hazirDugmesi.Size = new Size(135, 29);
        hazirDugmesi.TabIndex = 11;
        hazirDugmesi.Text = "&Hazır işaretle";
        hazirDugmesi.UseVisualStyleBackColor = true;

        teslimDugmesi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        teslimDugmesi.Location = new Point(687, 175);
        teslimDugmesi.Name = "teslimDugmesi";
        teslimDugmesi.Size = new Size(123, 29);
        teslimDugmesi.TabIndex = 12;
        teslimDugmesi.Text = "Tesli&m et";
        teslimDugmesi.UseVisualStyleBackColor = true;

        turSutunu.HeaderText = "Baskı türü";
        sayfaSutunu.HeaderText = "Sayfa";
        sayfaSutunu.FillWeight = 58;
        kopyaSutunu.HeaderText = "Kopya";
        kopyaSutunu.FillWeight = 58;
        fiyatSutunu.HeaderText = "Birim fiyat";
        toplamSutunu.HeaderText = "Toplam";
        durumSutunu.HeaderText = "Durum";
        durumSutunu.FillWeight = 105;
        teslimTarihiSutunu.HeaderText = "Teslim tarihi";
        teslimTarihiSutunu.FillWeight = 135;
        // Liste kayıt sırasını korur. Ücretler ekranda Türkçe para biçimiyle gösterilir.
        turSutunu.SortMode = DataGridViewColumnSortMode.NotSortable;
        sayfaSutunu.SortMode = DataGridViewColumnSortMode.NotSortable;
        kopyaSutunu.SortMode = DataGridViewColumnSortMode.NotSortable;
        fiyatSutunu.SortMode = DataGridViewColumnSortMode.NotSortable;
        toplamSutunu.SortMode = DataGridViewColumnSortMode.NotSortable;
        durumSutunu.SortMode = DataGridViewColumnSortMode.NotSortable;
        teslimTarihiSutunu.SortMode = DataGridViewColumnSortMode.NotSortable;

        talepListesi.AccessibleName = "Baskı talepleri";
        talepListesi.AllowUserToAddRows = false;
        talepListesi.AllowUserToDeleteRows = false;
        talepListesi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        talepListesi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        talepListesi.BackgroundColor = SystemColors.Window;
        talepListesi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        talepListesi.Columns.AddRange(turSutunu, sayfaSutunu, kopyaSutunu, fiyatSutunu, toplamSutunu,
            durumSutunu, teslimTarihiSutunu);
        talepListesi.Location = new Point(20, 216);
        talepListesi.MultiSelect = false;
        talepListesi.Name = "talepListesi";
        talepListesi.ReadOnly = true;
        talepListesi.RowHeadersVisible = false;
        talepListesi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        talepListesi.Size = new Size(790, 268);
        talepListesi.TabIndex = 10;

        AcceptButton = kaydetDugmesi;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(830, 504);
        Controls.AddRange([turEtiketi, tarifeSecimi, sayfaEtiketi, sayfaSayisi, kopyaEtiketi,
            kopyaSayisi, birimFiyatEtiketi, birimFiyatSonucu, toplamEtiketi, toplamSonucu,
            tarifeDugmesi, kaydetDugmesi, bildirim, listeEtiketi, bekleyenFiltresi, yenileDugmesi,
            hazirDugmesi, teslimDugmesi, talepListesi]);
        MinimumSize = new Size(700, 400);
        Name = "TalepFormu";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Baskı ve Çoğaltma Talep Takibi";

        ((System.ComponentModel.ISupportInitialize)talepListesi).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
