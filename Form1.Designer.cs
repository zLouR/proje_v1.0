#nullable enable
using System.ComponentModel;

namespace OBS;

// Bu dosya Visual Studio WinForms Tasarımcısı (Form Designer) ile %100 uyumlu standart formatta yazılmıştır.
// Solution Explorer'da Form1.cs dosyasına çift tıklayarak (veya Shift + F7 ile) tasarımı görsel olarak açabilirsiniz.
partial class Form1
{
    private IContainer? components = null;

    private Label lblDil = null!;
    private ComboBox cmbDil = null!;
    private TabControl tabControl1 = null!;
    private TabPage tabOgrenci = null!;
    private TabPage tabDers = null!;
    private TabPage tabDersKayit = null!;
    private TabPage tabRapor = null!;

    private GroupBox grpOgrenciBilgi = null!;
    private Label lblOgrNo = null!;
    private Label lblOgrAd = null!;
    private Label lblOgrSoyad = null!;
    private Label lblOgrBolum = null!;
    private TextBox txtOgrNo = null!;
    private TextBox txtOgrAd = null!;
    private TextBox txtOgrSoyad = null!;
    private TextBox txtOgrBolum = null!;
    private Button btnOgrEkle = null!;
    private Button btnOgrGuncelle = null!;
    private Button btnOgrSil = null!;
    private Button btnOgrTemizle = null!;
    private DataGridView dgvOgrenciler = null!;

    private GroupBox grpDersBilgi = null!;
    private Label lblDersKodu = null!;
    private Label lblDersAdi = null!;
    private Label lblDersKredi = null!;
    private TextBox txtDersKodu = null!;
    private TextBox txtDersAdi = null!;
    private NumericUpDown nudDersKredi = null!;
    private Button btnDersEkle = null!;
    private Button btnDersGuncelle = null!;
    private Button btnDersSil = null!;
    private Button btnDersTemizle = null!;
    private DataGridView dgvDersler = null!;

    private GroupBox grpKayitIslem = null!;
    private Label lblKayitOgrenci = null!;
    private Label lblKayitDers = null!;
    private ComboBox cmbKayitOgrenci = null!;
    private ComboBox cmbKayitDers = null!;
    private Button btnKayitEkle = null!;
    private Button btnKayitSil = null!;
    private DataGridView dgvDersKayitlari = null!;

    private GroupBox grpRaporSecim = null!;
    private RadioButton rbOgrenciListesi = null!;
    private RadioButton rbOgrenciDersleri = null!;
    private RadioButton rbDersDokumu = null!;
    private Label lblRaporSecim = null!;
    private ComboBox cmbRaporSecim = null!;
    private Button btnRaporGoster = null!;
    private Button btnTxtKaydet = null!;
    private DataGridView dgvRapor = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));
        this.lblDil = new Label();
        this.cmbDil = new ComboBox();
        this.tabControl1 = new TabControl();
        this.tabOgrenci = new TabPage();
        this.dgvOgrenciler = new DataGridView();
        this.grpOgrenciBilgi = new GroupBox();
        this.btnOgrTemizle = new Button();
        this.btnOgrSil = new Button();
        this.btnOgrGuncelle = new Button();
        this.btnOgrEkle = new Button();
        this.txtOgrBolum = new TextBox();
        this.lblOgrBolum = new Label();
        this.txtOgrSoyad = new TextBox();
        this.lblOgrSoyad = new Label();
        this.txtOgrAd = new TextBox();
        this.lblOgrAd = new Label();
        this.txtOgrNo = new TextBox();
        this.lblOgrNo = new Label();
        this.tabDers = new TabPage();
        this.dgvDersler = new DataGridView();
        this.grpDersBilgi = new GroupBox();
        this.btnDersTemizle = new Button();
        this.btnDersSil = new Button();
        this.btnDersGuncelle = new Button();
        this.btnDersEkle = new Button();
        this.nudDersKredi = new NumericUpDown();
        this.lblDersKredi = new Label();
        this.txtDersAdi = new TextBox();
        this.lblDersAdi = new Label();
        this.txtDersKodu = new TextBox();
        this.lblDersKodu = new Label();
        this.tabDersKayit = new TabPage();
        this.dgvDersKayitlari = new DataGridView();
        this.grpKayitIslem = new GroupBox();
        this.btnKayitSil = new Button();
        this.btnKayitEkle = new Button();
        this.cmbKayitDers = new ComboBox();
        this.lblKayitDers = new Label();
        this.cmbKayitOgrenci = new ComboBox();
        this.lblKayitOgrenci = new Label();
        this.tabRapor = new TabPage();
        this.dgvRapor = new DataGridView();
        this.grpRaporSecim = new GroupBox();
        this.btnTxtKaydet = new Button();
        this.btnRaporGoster = new Button();
        this.cmbRaporSecim = new ComboBox();
        this.lblRaporSecim = new Label();
        this.rbDersDokumu = new RadioButton();
        this.rbOgrenciDersleri = new RadioButton();
        this.rbOgrenciListesi = new RadioButton();
        this.tabControl1.SuspendLayout();
        this.tabOgrenci.SuspendLayout();
        ((ISupportInitialize)this.dgvOgrenciler).BeginInit();
        this.grpOgrenciBilgi.SuspendLayout();
        this.tabDers.SuspendLayout();
        ((ISupportInitialize)this.dgvDersler).BeginInit();
        this.grpDersBilgi.SuspendLayout();
        ((ISupportInitialize)this.nudDersKredi).BeginInit();
        this.tabDersKayit.SuspendLayout();
        ((ISupportInitialize)this.dgvDersKayitlari).BeginInit();
        this.grpKayitIslem.SuspendLayout();
        this.tabRapor.SuspendLayout();
        ((ISupportInitialize)this.dgvRapor).BeginInit();
        this.grpRaporSecim.SuspendLayout();
        this.SuspendLayout();
        //
        // lblDil
        //
        this.lblDil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.lblDil.Location = new Point(628, 15);
        this.lblDil.Name = "lblDil";
        this.lblDil.Size = new Size(92, 23);
        this.lblDil.TabIndex = 0;
        this.lblDil.TextAlign = ContentAlignment.MiddleRight;
        resources.ApplyResources(this.lblDil, "lblDil");
        //
        // cmbDil
        //
        this.cmbDil.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.cmbDil.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbDil.FormattingEnabled = true;
        this.cmbDil.Items.AddRange(new object[] { "Türkçe", "English", "Deutsch" });
        this.cmbDil.Location = new Point(726, 13);
        this.cmbDil.Name = "cmbDil";
        this.cmbDil.Size = new Size(134, 24);
        this.cmbDil.TabIndex = 1;
        this.cmbDil.SelectedIndexChanged += this.cmbDil_SelectedIndexChanged;
        //
        // tabControl1
        //
        this.tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.tabControl1.Controls.Add(this.tabOgrenci);
        this.tabControl1.Controls.Add(this.tabDers);
        this.tabControl1.Controls.Add(this.tabDersKayit);
        this.tabControl1.Controls.Add(this.tabRapor);
        this.tabControl1.Location = new Point(14, 48);
        this.tabControl1.Name = "tabControl1";
        this.tabControl1.SelectedIndex = 0;
        this.tabControl1.Size = new Size(850, 518);
        this.tabControl1.TabIndex = 2;
        //
        // tabOgrenci
        //
        this.tabOgrenci.Controls.Add(this.dgvOgrenciler);
        this.tabOgrenci.Controls.Add(this.grpOgrenciBilgi);
        this.tabOgrenci.Location = new Point(4, 25);
        this.tabOgrenci.Name = "tabOgrenci";
        this.tabOgrenci.Padding = new Padding(8);
        this.tabOgrenci.Size = new Size(842, 489);
        this.tabOgrenci.TabIndex = 0;
        this.tabOgrenci.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.tabOgrenci, "tabOgrenci");
        //
        // dgvOgrenciler
        //
        this.dgvOgrenciler.AllowUserToAddRows = false;
        this.dgvOgrenciler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dgvOgrenciler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvOgrenciler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvOgrenciler.Location = new Point(10, 158);
        this.dgvOgrenciler.MultiSelect = false;
        this.dgvOgrenciler.Name = "dgvOgrenciler";
        this.dgvOgrenciler.ReadOnly = true;
        this.dgvOgrenciler.RowHeadersVisible = false;
        this.dgvOgrenciler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvOgrenciler.Size = new Size(820, 318);
        this.dgvOgrenciler.TabIndex = 1;
        this.dgvOgrenciler.CellClick += this.dgvOgrenciler_CellClick;
        //
        // grpOgrenciBilgi
        //
        this.grpOgrenciBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.grpOgrenciBilgi.Controls.Add(this.btnOgrTemizle);
        this.grpOgrenciBilgi.Controls.Add(this.btnOgrSil);
        this.grpOgrenciBilgi.Controls.Add(this.btnOgrGuncelle);
        this.grpOgrenciBilgi.Controls.Add(this.btnOgrEkle);
        this.grpOgrenciBilgi.Controls.Add(this.txtOgrBolum);
        this.grpOgrenciBilgi.Controls.Add(this.lblOgrBolum);
        this.grpOgrenciBilgi.Controls.Add(this.txtOgrSoyad);
        this.grpOgrenciBilgi.Controls.Add(this.lblOgrSoyad);
        this.grpOgrenciBilgi.Controls.Add(this.txtOgrAd);
        this.grpOgrenciBilgi.Controls.Add(this.lblOgrAd);
        this.grpOgrenciBilgi.Controls.Add(this.txtOgrNo);
        this.grpOgrenciBilgi.Controls.Add(this.lblOgrNo);
        this.grpOgrenciBilgi.Location = new Point(10, 10);
        this.grpOgrenciBilgi.Name = "grpOgrenciBilgi";
        this.grpOgrenciBilgi.Size = new Size(820, 138);
        this.grpOgrenciBilgi.TabIndex = 0;
        this.grpOgrenciBilgi.TabStop = false;
        resources.ApplyResources(this.grpOgrenciBilgi, "grpOgrenciBilgi");
        //
        // lblOgrNo
        //
        this.lblOgrNo.Location = new Point(16, 30);
        this.lblOgrNo.Name = "lblOgrNo";
        this.lblOgrNo.Size = new Size(105, 22);
        this.lblOgrNo.TabIndex = 0;
        resources.ApplyResources(this.lblOgrNo, "lblOgrNo");
        //
        // txtOgrNo
        //
        this.txtOgrNo.Location = new Point(125, 27);
        this.txtOgrNo.Name = "txtOgrNo";
        this.txtOgrNo.Size = new Size(220, 24);
        this.txtOgrNo.TabIndex = 1;
        //
        // lblOgrAd
        //
        this.lblOgrAd.Location = new Point(380, 30);
        this.lblOgrAd.Name = "lblOgrAd";
        this.lblOgrAd.Size = new Size(95, 22);
        this.lblOgrAd.TabIndex = 2;
        resources.ApplyResources(this.lblOgrAd, "lblOgrAd");
        //
        // txtOgrAd
        //
        this.txtOgrAd.Location = new Point(480, 27);
        this.txtOgrAd.Name = "txtOgrAd";
        this.txtOgrAd.Size = new Size(220, 24);
        this.txtOgrAd.TabIndex = 3;
        //
        // lblOgrSoyad
        //
        this.lblOgrSoyad.Location = new Point(16, 65);
        this.lblOgrSoyad.Name = "lblOgrSoyad";
        this.lblOgrSoyad.Size = new Size(105, 22);
        this.lblOgrSoyad.TabIndex = 4;
        resources.ApplyResources(this.lblOgrSoyad, "lblOgrSoyad");
        //
        // txtOgrSoyad
        //
        this.txtOgrSoyad.Location = new Point(125, 62);
        this.txtOgrSoyad.Name = "txtOgrSoyad";
        this.txtOgrSoyad.Size = new Size(220, 24);
        this.txtOgrSoyad.TabIndex = 5;
        //
        // lblOgrBolum
        //
        this.lblOgrBolum.Location = new Point(380, 65);
        this.lblOgrBolum.Name = "lblOgrBolum";
        this.lblOgrBolum.Size = new Size(95, 22);
        this.lblOgrBolum.TabIndex = 6;
        resources.ApplyResources(this.lblOgrBolum, "lblOgrBolum");
        //
        // txtOgrBolum
        //
        this.txtOgrBolum.Location = new Point(480, 62);
        this.txtOgrBolum.Name = "txtOgrBolum";
        this.txtOgrBolum.Size = new Size(220, 24);
        this.txtOgrBolum.TabIndex = 7;
        //
        // btnOgrEkle
        //
        this.btnOgrEkle.Location = new Point(125, 98);
        this.btnOgrEkle.Name = "btnOgrEkle";
        this.btnOgrEkle.Size = new Size(105, 30);
        this.btnOgrEkle.TabIndex = 8;
        this.btnOgrEkle.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnOgrEkle, "btnOgrEkle");
        this.btnOgrEkle.Click += this.btnOgrEkle_Click;
        //
        // btnOgrGuncelle
        //
        this.btnOgrGuncelle.Location = new Point(238, 98);
        this.btnOgrGuncelle.Name = "btnOgrGuncelle";
        this.btnOgrGuncelle.Size = new Size(110, 30);
        this.btnOgrGuncelle.TabIndex = 9;
        this.btnOgrGuncelle.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnOgrGuncelle, "btnOgrGuncelle");
        this.btnOgrGuncelle.Click += this.btnOgrGuncelle_Click;
        //
        // btnOgrSil
        //
        this.btnOgrSil.Location = new Point(356, 98);
        this.btnOgrSil.Name = "btnOgrSil";
        this.btnOgrSil.Size = new Size(95, 30);
        this.btnOgrSil.TabIndex = 10;
        this.btnOgrSil.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnOgrSil, "btnOgrSil");
        this.btnOgrSil.Click += this.btnOgrSil_Click;
        //
        // btnOgrTemizle
        //
        this.btnOgrTemizle.Location = new Point(459, 98);
        this.btnOgrTemizle.Name = "btnOgrTemizle";
        this.btnOgrTemizle.Size = new Size(95, 30);
        this.btnOgrTemizle.TabIndex = 11;
        this.btnOgrTemizle.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnOgrTemizle, "btnOgrTemizle");
        this.btnOgrTemizle.Click += this.btnOgrTemizle_Click;
        //
        // tabDers
        //
        this.tabDers.Controls.Add(this.dgvDersler);
        this.tabDers.Controls.Add(this.grpDersBilgi);
        this.tabDers.Location = new Point(4, 25);
        this.tabDers.Name = "tabDers";
        this.tabDers.Padding = new Padding(8);
        this.tabDers.Size = new Size(842, 489);
        this.tabDers.TabIndex = 1;
        this.tabDers.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.tabDers, "tabDers");
        //
        // dgvDersler
        //
        this.dgvDersler.AllowUserToAddRows = false;
        this.dgvDersler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dgvDersler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDersler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvDersler.Location = new Point(10, 158);
        this.dgvDersler.MultiSelect = false;
        this.dgvDersler.Name = "dgvDersler";
        this.dgvDersler.ReadOnly = true;
        this.dgvDersler.RowHeadersVisible = false;
        this.dgvDersler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvDersler.Size = new Size(820, 318);
        this.dgvDersler.TabIndex = 1;
        this.dgvDersler.CellClick += this.dgvDersler_CellClick;
        //
        // grpDersBilgi
        //
        this.grpDersBilgi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.grpDersBilgi.Controls.Add(this.btnDersTemizle);
        this.grpDersBilgi.Controls.Add(this.btnDersSil);
        this.grpDersBilgi.Controls.Add(this.btnDersGuncelle);
        this.grpDersBilgi.Controls.Add(this.btnDersEkle);
        this.grpDersBilgi.Controls.Add(this.nudDersKredi);
        this.grpDersBilgi.Controls.Add(this.lblDersKredi);
        this.grpDersBilgi.Controls.Add(this.txtDersAdi);
        this.grpDersBilgi.Controls.Add(this.lblDersAdi);
        this.grpDersBilgi.Controls.Add(this.txtDersKodu);
        this.grpDersBilgi.Controls.Add(this.lblDersKodu);
        this.grpDersBilgi.Location = new Point(10, 10);
        this.grpDersBilgi.Name = "grpDersBilgi";
        this.grpDersBilgi.Size = new Size(820, 138);
        this.grpDersBilgi.TabIndex = 0;
        this.grpDersBilgi.TabStop = false;
        resources.ApplyResources(this.grpDersBilgi, "grpDersBilgi");
        //
        // lblDersKodu
        //
        this.lblDersKodu.Location = new Point(16, 30);
        this.lblDersKodu.Name = "lblDersKodu";
        this.lblDersKodu.Size = new Size(105, 22);
        this.lblDersKodu.TabIndex = 0;
        resources.ApplyResources(this.lblDersKodu, "lblDersKodu");
        //
        // txtDersKodu
        //
        this.txtDersKodu.Location = new Point(125, 27);
        this.txtDersKodu.Name = "txtDersKodu";
        this.txtDersKodu.Size = new Size(200, 24);
        this.txtDersKodu.TabIndex = 1;
        //
        // lblDersAdi
        //
        this.lblDersAdi.Location = new Point(355, 30);
        this.lblDersAdi.Name = "lblDersAdi";
        this.lblDersAdi.Size = new Size(95, 22);
        this.lblDersAdi.TabIndex = 2;
        resources.ApplyResources(this.lblDersAdi, "lblDersAdi");
        //
        // txtDersAdi
        //
        this.txtDersAdi.Location = new Point(455, 27);
        this.txtDersAdi.Name = "txtDersAdi";
        this.txtDersAdi.Size = new Size(270, 24);
        this.txtDersAdi.TabIndex = 3;
        //
        // lblDersKredi
        //
        this.lblDersKredi.Location = new Point(16, 65);
        this.lblDersKredi.Name = "lblDersKredi";
        this.lblDersKredi.Size = new Size(105, 22);
        this.lblDersKredi.TabIndex = 4;
        resources.ApplyResources(this.lblDersKredi, "lblDersKredi");
        //
        // nudDersKredi
        //
        this.nudDersKredi.Location = new Point(125, 62);
        this.nudDersKredi.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
        this.nudDersKredi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudDersKredi.Name = "nudDersKredi";
        this.nudDersKredi.Size = new Size(90, 24);
        this.nudDersKredi.TabIndex = 5;
        this.nudDersKredi.Value = new decimal(new int[] { 3, 0, 0, 0 });
        //
        // btnDersEkle
        //
        this.btnDersEkle.Location = new Point(125, 98);
        this.btnDersEkle.Name = "btnDersEkle";
        this.btnDersEkle.Size = new Size(105, 30);
        this.btnDersEkle.TabIndex = 6;
        this.btnDersEkle.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnDersEkle, "btnDersEkle");
        this.btnDersEkle.Click += this.btnDersEkle_Click;
        //
        // btnDersGuncelle
        //
        this.btnDersGuncelle.Location = new Point(238, 98);
        this.btnDersGuncelle.Name = "btnDersGuncelle";
        this.btnDersGuncelle.Size = new Size(110, 30);
        this.btnDersGuncelle.TabIndex = 7;
        this.btnDersGuncelle.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnDersGuncelle, "btnDersGuncelle");
        this.btnDersGuncelle.Click += this.btnDersGuncelle_Click;
        //
        // btnDersSil
        //
        this.btnDersSil.Location = new Point(356, 98);
        this.btnDersSil.Name = "btnDersSil";
        this.btnDersSil.Size = new Size(95, 30);
        this.btnDersSil.TabIndex = 8;
        this.btnDersSil.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnDersSil, "btnDersSil");
        this.btnDersSil.Click += this.btnDersSil_Click;
        //
        // btnDersTemizle
        //
        this.btnDersTemizle.Location = new Point(459, 98);
        this.btnDersTemizle.Name = "btnDersTemizle";
        this.btnDersTemizle.Size = new Size(95, 30);
        this.btnDersTemizle.TabIndex = 9;
        this.btnDersTemizle.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnDersTemizle, "btnDersTemizle");
        this.btnDersTemizle.Click += this.btnDersTemizle_Click;
        //
        // tabDersKayit
        //
        this.tabDersKayit.Controls.Add(this.dgvDersKayitlari);
        this.tabDersKayit.Controls.Add(this.grpKayitIslem);
        this.tabDersKayit.Location = new Point(4, 25);
        this.tabDersKayit.Name = "tabDersKayit";
        this.tabDersKayit.Padding = new Padding(8);
        this.tabDersKayit.Size = new Size(842, 489);
        this.tabDersKayit.TabIndex = 2;
        this.tabDersKayit.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.tabDersKayit, "tabDersKayit");
        //
        // dgvDersKayitlari
        //
        this.dgvDersKayitlari.AllowUserToAddRows = false;
        this.dgvDersKayitlari.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dgvDersKayitlari.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDersKayitlari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvDersKayitlari.Location = new Point(10, 138);
        this.dgvDersKayitlari.MultiSelect = false;
        this.dgvDersKayitlari.Name = "dgvDersKayitlari";
        this.dgvDersKayitlari.ReadOnly = true;
        this.dgvDersKayitlari.RowHeadersVisible = false;
        this.dgvDersKayitlari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvDersKayitlari.Size = new Size(820, 338);
        this.dgvDersKayitlari.TabIndex = 1;
        //
        // grpKayitIslem
        //
        this.grpKayitIslem.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.grpKayitIslem.Controls.Add(this.btnKayitSil);
        this.grpKayitIslem.Controls.Add(this.btnKayitEkle);
        this.grpKayitIslem.Controls.Add(this.cmbKayitDers);
        this.grpKayitIslem.Controls.Add(this.lblKayitDers);
        this.grpKayitIslem.Controls.Add(this.cmbKayitOgrenci);
        this.grpKayitIslem.Controls.Add(this.lblKayitOgrenci);
        this.grpKayitIslem.Location = new Point(10, 10);
        this.grpKayitIslem.Name = "grpKayitIslem";
        this.grpKayitIslem.Size = new Size(820, 118);
        this.grpKayitIslem.TabIndex = 0;
        this.grpKayitIslem.TabStop = false;
        resources.ApplyResources(this.grpKayitIslem, "grpKayitIslem");
        //
        // lblKayitOgrenci
        //
        this.lblKayitOgrenci.Location = new Point(16, 32);
        this.lblKayitOgrenci.Name = "lblKayitOgrenci";
        this.lblKayitOgrenci.Size = new Size(100, 22);
        this.lblKayitOgrenci.TabIndex = 0;
        resources.ApplyResources(this.lblKayitOgrenci, "lblKayitOgrenci");
        //
        // cmbKayitOgrenci
        //
        this.cmbKayitOgrenci.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbKayitOgrenci.FormattingEnabled = true;
        this.cmbKayitOgrenci.Location = new Point(120, 29);
        this.cmbKayitOgrenci.Name = "cmbKayitOgrenci";
        this.cmbKayitOgrenci.Size = new Size(280, 24);
        this.cmbKayitOgrenci.TabIndex = 1;
        //
        // lblKayitDers
        //
        this.lblKayitDers.Location = new Point(425, 32);
        this.lblKayitDers.Name = "lblKayitDers";
        this.lblKayitDers.Size = new Size(75, 22);
        this.lblKayitDers.TabIndex = 2;
        resources.ApplyResources(this.lblKayitDers, "lblKayitDers");
        //
        // cmbKayitDers
        //
        this.cmbKayitDers.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbKayitDers.FormattingEnabled = true;
        this.cmbKayitDers.Location = new Point(505, 29);
        this.cmbKayitDers.Name = "cmbKayitDers";
        this.cmbKayitDers.Size = new Size(290, 24);
        this.cmbKayitDers.TabIndex = 3;
        //
        // btnKayitEkle
        //
        this.btnKayitEkle.Location = new Point(120, 72);
        this.btnKayitEkle.Name = "btnKayitEkle";
        this.btnKayitEkle.Size = new Size(135, 32);
        this.btnKayitEkle.TabIndex = 4;
        this.btnKayitEkle.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnKayitEkle, "btnKayitEkle");
        this.btnKayitEkle.Click += this.btnKayitEkle_Click;
        //
        // btnKayitSil
        //
        this.btnKayitSil.Location = new Point(265, 72);
        this.btnKayitSil.Name = "btnKayitSil";
        this.btnKayitSil.Size = new Size(145, 32);
        this.btnKayitSil.TabIndex = 5;
        this.btnKayitSil.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnKayitSil, "btnKayitSil");
        this.btnKayitSil.Click += this.btnKayitSil_Click;
        //
        // tabRapor
        //
        this.tabRapor.Controls.Add(this.dgvRapor);
        this.tabRapor.Controls.Add(this.grpRaporSecim);
        this.tabRapor.Location = new Point(4, 25);
        this.tabRapor.Name = "tabRapor";
        this.tabRapor.Padding = new Padding(8);
        this.tabRapor.Size = new Size(842, 489);
        this.tabRapor.TabIndex = 3;
        this.tabRapor.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.tabRapor, "tabRapor");
        //
        // dgvRapor
        //
        this.dgvRapor.AllowUserToAddRows = false;
        this.dgvRapor.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        this.dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvRapor.Location = new Point(10, 158);
        this.dgvRapor.MultiSelect = false;
        this.dgvRapor.Name = "dgvRapor";
        this.dgvRapor.ReadOnly = true;
        this.dgvRapor.RowHeadersVisible = false;
        this.dgvRapor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        this.dgvRapor.Size = new Size(820, 318);
        this.dgvRapor.TabIndex = 1;
        //
        // grpRaporSecim
        //
        this.grpRaporSecim.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.grpRaporSecim.Controls.Add(this.btnTxtKaydet);
        this.grpRaporSecim.Controls.Add(this.btnRaporGoster);
        this.grpRaporSecim.Controls.Add(this.cmbRaporSecim);
        this.grpRaporSecim.Controls.Add(this.lblRaporSecim);
        this.grpRaporSecim.Controls.Add(this.rbDersDokumu);
        this.grpRaporSecim.Controls.Add(this.rbOgrenciDersleri);
        this.grpRaporSecim.Controls.Add(this.rbOgrenciListesi);
        this.grpRaporSecim.Location = new Point(10, 10);
        this.grpRaporSecim.Name = "grpRaporSecim";
        this.grpRaporSecim.Size = new Size(820, 138);
        this.grpRaporSecim.TabIndex = 0;
        this.grpRaporSecim.TabStop = false;
        resources.ApplyResources(this.grpRaporSecim, "grpRaporSecim");
        //
        // rbOgrenciListesi
        //
        this.rbOgrenciListesi.Checked = true;
        this.rbOgrenciListesi.Location = new Point(18, 28);
        this.rbOgrenciListesi.Name = "rbOgrenciListesi";
        this.rbOgrenciListesi.Size = new Size(250, 24);
        this.rbOgrenciListesi.TabIndex = 0;
        this.rbOgrenciListesi.TabStop = true;
        this.rbOgrenciListesi.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.rbOgrenciListesi, "rbOgrenciListesi");
        this.rbOgrenciListesi.CheckedChanged += this.RaporSecenekDegisti;
        //
        // rbOgrenciDersleri
        //
        this.rbOgrenciDersleri.Location = new Point(275, 28);
        this.rbOgrenciDersleri.Name = "rbOgrenciDersleri";
        this.rbOgrenciDersleri.Size = new Size(265, 24);
        this.rbOgrenciDersleri.TabIndex = 1;
        this.rbOgrenciDersleri.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.rbOgrenciDersleri, "rbOgrenciDersleri");
        this.rbOgrenciDersleri.CheckedChanged += this.RaporSecenekDegisti;
        //
        // rbDersDokumu
        //
        this.rbDersDokumu.Location = new Point(548, 28);
        this.rbDersDokumu.Name = "rbDersDokumu";
        this.rbDersDokumu.Size = new Size(260, 24);
        this.rbDersDokumu.TabIndex = 2;
        this.rbDersDokumu.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.rbDersDokumu, "rbDersDokumu");
        this.rbDersDokumu.CheckedChanged += this.RaporSecenekDegisti;
        //
        // lblRaporSecim
        //
        this.lblRaporSecim.Location = new Point(18, 66);
        this.lblRaporSecim.Name = "lblRaporSecim";
        this.lblRaporSecim.Size = new Size(105, 22);
        this.lblRaporSecim.TabIndex = 3;
        resources.ApplyResources(this.lblRaporSecim, "lblRaporSecim");
        //
        // cmbRaporSecim
        //
        this.cmbRaporSecim.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbRaporSecim.FormattingEnabled = true;
        this.cmbRaporSecim.Location = new Point(128, 63);
        this.cmbRaporSecim.Name = "cmbRaporSecim";
        this.cmbRaporSecim.Size = new Size(340, 24);
        this.cmbRaporSecim.TabIndex = 4;
        //
        // btnRaporGoster
        //
        this.btnRaporGoster.Location = new Point(128, 98);
        this.btnRaporGoster.Name = "btnRaporGoster";
        this.btnRaporGoster.Size = new Size(140, 30);
        this.btnRaporGoster.TabIndex = 5;
        this.btnRaporGoster.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnRaporGoster, "btnRaporGoster");
        this.btnRaporGoster.Click += this.btnRaporGoster_Click;
        //
        // btnTxtKaydet
        //
        this.btnTxtKaydet.Location = new Point(278, 98);
        this.btnTxtKaydet.Name = "btnTxtKaydet";
        this.btnTxtKaydet.Size = new Size(155, 30);
        this.btnTxtKaydet.TabIndex = 6;
        this.btnTxtKaydet.UseVisualStyleBackColor = true;
        resources.ApplyResources(this.btnTxtKaydet, "btnTxtKaydet");
        this.btnTxtKaydet.Click += this.btnTxtKaydet_Click;
        //
        // Form1
        //
        this.AutoScaleDimensions = new SizeF(7F, 16F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(880, 580);
        this.Controls.Add(this.tabControl1);
        this.Controls.Add(this.cmbDil);
        this.Controls.Add(this.lblDil);
        this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        this.MinimumSize = new Size(860, 560);
        this.Name = "Form1";
        this.StartPosition = FormStartPosition.CenterScreen;
        resources.ApplyResources(this, "$this");
        this.tabControl1.ResumeLayout(false);
        this.tabOgrenci.ResumeLayout(false);
        ((ISupportInitialize)this.dgvOgrenciler).EndInit();
        this.grpOgrenciBilgi.ResumeLayout(false);
        this.grpOgrenciBilgi.PerformLayout();
        this.tabDers.ResumeLayout(false);
        ((ISupportInitialize)this.dgvDersler).EndInit();
        this.grpDersBilgi.ResumeLayout(false);
        this.grpDersBilgi.PerformLayout();
        ((ISupportInitialize)this.nudDersKredi).EndInit();
        this.tabDersKayit.ResumeLayout(false);
        ((ISupportInitialize)this.dgvDersKayitlari).EndInit();
        this.grpKayitIslem.ResumeLayout(false);
        this.tabRapor.ResumeLayout(false);
        ((ISupportInitialize)this.dgvRapor).EndInit();
        this.grpRaporSecim.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion
}
