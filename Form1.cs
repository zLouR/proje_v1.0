using System.Data;
using System.Globalization;
using System.Resources;
using System.Text;

namespace OBS;

// Öğrenci Bilgi Sistemi (OBS) Ana Formu — Tek pencere içinde 4 modül + 3 dil (TR / EN / DE) desteği.
public partial class Form1 : Form
{
    // DataGridView'den seçilen öğrenci veya dersin veritabanı ID'sini hafızada tutar.
    // 0 ise henüz bir satır seçilmemiş demektir (Güncelle ve Sil butonları önce bu değeri kontrol eder).
    private int _seciliOgrenciId = 0;
    private int _seciliDersId = 0;

    // Form1 kaynak dosyalarından (Form1.resx / Form1.en-US.resx / Form1.de-DE.resx)
    // sütun başlıkları ve MessageBox mesajlarını aktif dile göre okumamızı sağlar.
    private readonly ResourceManager _rm = new ResourceManager(typeof(Form1));

    // =========================================================================
    // CONSTRUCTOR (YAPICI METOT)
    // =========================================================================
    public Form1()
    {
        // Program açılırken Properties.Settings.Default.Dil ayarında kayıtlı dili (varsayılan "tr-TR")
        // doğrudan (if bloğu kullanmadan) geçerli iş parçacığının UI kültürüne atıyoruz.
        // Böylece hemen altındaki InitializeComponent() tüm kontrolleri doğru dilde oluşturur!
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(Properties.Settings.Default.Dil);
        InitializeComponent();
        AktifDiliComboBoxtaSec();

        // Form ekranda ilk kez açıldığında veritabanındaki tüm verileri yüklemek için Load olayını bağlıyoruz.
        Load += Form1_Load;
    }

    // Form yüklendiğinde bir kez çalışır ve 4 sekmedeki tüm tablo/listeleri doldurur.
    private void Form1_Load(object? sender, EventArgs e)
    {
        VerileriYukle();
    }

    // =========================================================================
    // ÇOKLU DİL (MULTI-LANGUAGE) YÖNETİMİ
    // =========================================================================
    // Dil butonlarından birine basıldığında çalışan standart WinForms dil değiştirme metodu:
    private void DiliDegistir(string secilen)
    {
        // Kullanıcının o an açık olduğu sekmeyi saklıyoruz ki dil değişince başka sekmeye atlamasın.
        int aktifSekme = tabControl1.SelectedIndex;

        // 1. Seçilen dil kodunu ("tr-TR", "en-US", "de-DE") kullanıcı ayarlarına yaz ve diske kaydet.
        Properties.Settings.Default.Dil = secilen;
        Properties.Settings.Default.Save();

        // 2. Aktif arayüz kültürünü yeni seçilen dile çevir.
        Thread.CurrentThread.CurrentUICulture = new CultureInfo(Properties.Settings.Default.Dil);

        // 3. Ekrandaki eski dildeki tüm kontrolleri sil ve InitializeComponent() ile yeni dilde yeniden kur.
        this.Controls.Clear();
        InitializeComponent();
        AktifDiliComboBoxtaSec();

        // 4. Kullanıcının kaldığı sekmeyi geri getir ve DataGridView / ComboBox verilerini yeniden yükle
        //    (Controls.Clear() + InitializeComponent() sonrası tablolar boşalacağı için bu adım zorunludur).
        tabControl1.SelectedIndex = aktifSekme;
        VerileriYukle();
    }

    // Aktif kayıtlı dili ("tr-TR", "en-US", "de-DE") sağ üstteki cmbDil açılır listesinde seçili gösterir.
    private void AktifDiliComboBoxtaSec()
    {
        cmbDil.SelectedIndex = Properties.Settings.Default.Dil switch
        {
            "en-US" => 1,
            "de-DE" => 2,
            _ => 0
        };
    }

    // Sağ üstteki dil ComboBox'ından seçim yapıldığında seçilen dile karşılık gelen kültür koduyla DiliDegistir() çağrılır.
    private void cmbDil_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string secilen = cmbDil.SelectedIndex switch
        {
            1 => "en-US",
            2 => "de-DE",
            _ => "tr-TR"
        };

        // Zaten aktif olan dil seçildiyse formu gereksiz yere tekrar yenileme.
        if (secilen == Properties.Settings.Default.Dil) return;

        DiliDegistir(secilen);
    }

    // Verilen anahtarın (örn. "ColOgrenciNo" veya "MsgBosAlan") aktif dildeki karşılığını .resx'ten okur.
    private string Ceviri(string anahtar) =>
        _rm.GetString(anahtar, Thread.CurrentThread.CurrentUICulture) ?? anahtar;

    // Tüm sekmelerdeki tabloları ve ComboBox listelerini veritabanından tazeleyerek birbirleriyle senkron tutar.
    private void VerileriYukle()
    {
        OgrencileriListele();
        DersleriListele();
        KayitListeleriniDoldur();
        DersKayitlariniListele();
        RaporFiltresiniDoldur();
    }

    // =========================================================================
    // SEKME 1: ÖĞRENCİ YÖNETİMİ (EKLE, GÜNCELLE, SİL, SATIRDAN DOLDUR)
    // =========================================================================
    private void OgrencileriListele()
    {
        // Veritabanından tüm öğrencileri çekip doğrudan DataGridView'in DataSource özelliğine bağlıyoruz.
        dgvOgrenciler.DataSource = Veritabani.Listele(
            "SELECT Id, OgrenciNo, Ad, Soyad, Bolum FROM Ogrenciler ORDER BY OgrenciNo");

        // Id sütunu teknik bir anahtar olduğu için gizlenir; diğer sütun başlıkları aktif dile göre ayarlanır.
        dgvOgrenciler.Columns["Id"]!.Visible = false;
        dgvOgrenciler.Columns["OgrenciNo"]!.HeaderText = Ceviri("ColOgrenciNo");
        dgvOgrenciler.Columns["Ad"]!.HeaderText = Ceviri("ColAd");
        dgvOgrenciler.Columns["Soyad"]!.HeaderText = Ceviri("ColSoyad");
        dgvOgrenciler.Columns["Bolum"]!.HeaderText = Ceviri("ColBolum");
        dgvOgrenciler.ClearSelection();
    }

    // DataGridView'de bir öğrenci satırına tıklandığında o satırdaki bilgileri üstteki TextBox'lara otomatik doldurur.
    private void dgvOgrenciler_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        // e.RowIndex < 0 ise kullanıcı veri satırına değil sütun başlığına tıklamıştır; işlem yapma.
        if (e.RowIndex < 0) return;

        DataGridViewRow satir = dgvOgrenciler.Rows[e.RowIndex];
        // Seçili öğrencinin gizli Id değerini Güncelle/Sil işlemleri için değişkene kaydediyoruz.
        _seciliOgrenciId = Convert.ToInt32(satir.Cells["Id"].Value);
        txtOgrNo.Text = satir.Cells["OgrenciNo"].Value?.ToString() ?? "";
        txtOgrAd.Text = satir.Cells["Ad"].Value?.ToString() ?? "";
        txtOgrSoyad.Text = satir.Cells["Soyad"].Value?.ToString() ?? "";
        txtOgrBolum.Text = satir.Cells["Bolum"].Value?.ToString() ?? "";
    }

    // "Ekle" butonu: Boş alan ve mükerrer öğrenci numarası kontrolü yapıp yeni öğrenciyi INSERT eder.
    private void btnOgrEkle_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtOgrNo.Text) ||
            string.IsNullOrWhiteSpace(txtOgrAd.Text) ||
            string.IsNullOrWhiteSpace(txtOgrSoyad.Text) ||
            string.IsNullOrWhiteSpace(txtOgrBolum.Text))
        {
            MessageBox.Show(Ceviri("MsgBosAlan"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Aynı öğrenci numarası veritabanında zaten varsa kullanıcıyı uyar ve eklemeyi durdur.
        int varMi = Veritabani.SayiGetir(
            "SELECT COUNT(1) FROM Ogrenciler WHERE OgrenciNo = @no COLLATE NOCASE",
            ("@no", txtOgrNo.Text.Trim()));

        if (varMi > 0)
        {
            MessageBox.Show(Ceviri("MsgMukerrerNo"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Veritabani.KomutCalistir(
            "INSERT INTO Ogrenciler (OgrenciNo, Ad, Soyad, Bolum) VALUES (@no, @ad, @soyad, @bolum)",
            ("@no", txtOgrNo.Text.Trim()),
            ("@ad", txtOgrAd.Text.Trim()),
            ("@soyad", txtOgrSoyad.Text.Trim()),
            ("@bolum", txtOgrBolum.Text.Trim()));

        // Ekleme sonrası kutuları temizle ve diğer sekmelerdeki ComboBox'lar dahil her şeyi yenile.
        OgrenciTemizle();
        VerileriYukle();
    }

    // "Güncelle" butonu: Tablodan seçilen öğrencinin (_seciliOgrenciId) bilgilerini TextBox'lardaki yeni değerlerle günceller.
    private void btnOgrGuncelle_Click(object? sender, EventArgs e)
    {
        if (_seciliOgrenciId == 0)
        {
            MessageBox.Show(Ceviri("MsgSecimYapin"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtOgrNo.Text) ||
            string.IsNullOrWhiteSpace(txtOgrAd.Text) ||
            string.IsNullOrWhiteSpace(txtOgrSoyad.Text) ||
            string.IsNullOrWhiteSpace(txtOgrBolum.Text))
        {
            MessageBox.Show(Ceviri("MsgBosAlan"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // WHERE Id = @id koşulu sayesinde sadece seçili öğrenci güncellenir.
        Veritabani.KomutCalistir(
            "UPDATE Ogrenciler SET OgrenciNo = @no, Ad = @ad, Soyad = @soyad, Bolum = @bolum WHERE Id = @id",
            ("@no", txtOgrNo.Text.Trim()),
            ("@ad", txtOgrAd.Text.Trim()),
            ("@soyad", txtOgrSoyad.Text.Trim()),
            ("@bolum", txtOgrBolum.Text.Trim()),
            ("@id", _seciliOgrenciId));

        OgrenciTemizle();
        VerileriYukle();
    }

    // "Sil" butonu: Kullanıcıdan onay alıp seçili öğrenciyi siler (ON DELETE CASCADE ile ders kayıtları da otomatik temizlenir).
    private void btnOgrSil_Click(object? sender, EventArgs e)
    {
        if (_seciliOgrenciId == 0)
        {
            MessageBox.Show(Ceviri("MsgSecimYapin"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult onay = MessageBox.Show(
            Ceviri("MsgSilOnay"), Ceviri("MsgOnayBaslik"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (onay == DialogResult.Yes)
        {
            Veritabani.KomutCalistir("DELETE FROM Ogrenciler WHERE Id = @id", ("@id", _seciliOgrenciId));
            OgrenciTemizle();
            VerileriYukle();
        }
    }

    private void btnOgrTemizle_Click(object? sender, EventArgs e) => OgrenciTemizle();

    // Giriş kutularını ve seçili öğrenci ID'sini sıfırlar.
    private void OgrenciTemizle()
    {
        _seciliOgrenciId = 0;
        txtOgrNo.Clear();
        txtOgrAd.Clear();
        txtOgrSoyad.Clear();
        txtOgrBolum.Clear();
        dgvOgrenciler.ClearSelection();
    }

    // =========================================================================
    // SEKME 2: DERS YÖNETİMİ (EKLE, GÜNCELLE, SİL, SATIRDAN DOLDUR)
    // =========================================================================
    private void DersleriListele()
    {
        dgvDersler.DataSource = Veritabani.Listele(
            "SELECT Id, DersKodu, DersAdi, Kredi FROM Dersler ORDER BY DersKodu");

        dgvDersler.Columns["Id"]!.Visible = false;
        dgvDersler.Columns["DersKodu"]!.HeaderText = Ceviri("ColDersKodu");
        dgvDersler.Columns["DersAdi"]!.HeaderText = Ceviri("ColDersAdi");
        dgvDersler.Columns["Kredi"]!.HeaderText = Ceviri("ColKredi");
        dgvDersler.ClearSelection();
    }

    // DataGridView'de bir ders satırına tıklandığında ders bilgilerini otomatik olarak üstteki kontrollere doldurur.
    private void dgvDersler_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        DataGridViewRow satir = dgvDersler.Rows[e.RowIndex];
        _seciliDersId = Convert.ToInt32(satir.Cells["Id"].Value);
        txtDersKodu.Text = satir.Cells["DersKodu"].Value?.ToString() ?? "";
        txtDersAdi.Text = satir.Cells["DersAdi"].Value?.ToString() ?? "";
        nudDersKredi.Value = Convert.ToDecimal(satir.Cells["Kredi"].Value);
    }

    // Yeni ders ekler (ders kodu standart olarak BÜYÜK HARF kaydedilir: "bil101" -> "BIL101").
    private void btnDersEkle_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDersKodu.Text) || string.IsNullOrWhiteSpace(txtDersAdi.Text))
        {
            MessageBox.Show(Ceviri("MsgBosAlan"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int varMi = Veritabani.SayiGetir(
            "SELECT COUNT(1) FROM Dersler WHERE DersKodu = @kod COLLATE NOCASE",
            ("@kod", txtDersKodu.Text.Trim()));

        if (varMi > 0)
        {
            MessageBox.Show(Ceviri("MsgMukerrerDers"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Veritabani.KomutCalistir(
            "INSERT INTO Dersler (DersKodu, DersAdi, Kredi) VALUES (@kod, @ad, @kredi)",
            ("@kod", txtDersKodu.Text.Trim().ToUpperInvariant()),
            ("@ad", txtDersAdi.Text.Trim()),
            ("@kredi", (int)nudDersKredi.Value));

        DersTemizle();
        VerileriYukle();
    }

    // Seçili dersin bilgilerini günceller.
    private void btnDersGuncelle_Click(object? sender, EventArgs e)
    {
        if (_seciliDersId == 0)
        {
            MessageBox.Show(Ceviri("MsgSecimYapin"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtDersKodu.Text) || string.IsNullOrWhiteSpace(txtDersAdi.Text))
        {
            MessageBox.Show(Ceviri("MsgBosAlan"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Veritabani.KomutCalistir(
            "UPDATE Dersler SET DersKodu = @kod, DersAdi = @ad, Kredi = @kredi WHERE Id = @id",
            ("@kod", txtDersKodu.Text.Trim().ToUpperInvariant()),
            ("@ad", txtDersAdi.Text.Trim()),
            ("@kredi", (int)nudDersKredi.Value),
            ("@id", _seciliDersId));

        DersTemizle();
        VerileriYukle();
    }

    // Seçili dersi kullanıcı onayıyla siler.
    private void btnDersSil_Click(object? sender, EventArgs e)
    {
        if (_seciliDersId == 0)
        {
            MessageBox.Show(Ceviri("MsgSecimYapin"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult onay = MessageBox.Show(
            Ceviri("MsgSilOnay"), Ceviri("MsgOnayBaslik"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (onay == DialogResult.Yes)
        {
            Veritabani.KomutCalistir("DELETE FROM Dersler WHERE Id = @id", ("@id", _seciliDersId));
            DersTemizle();
            VerileriYukle();
        }
    }

    private void btnDersTemizle_Click(object? sender, EventArgs e) => DersTemizle();

    private void DersTemizle()
    {
        _seciliDersId = 0;
        txtDersKodu.Clear();
        txtDersAdi.Clear();
        nudDersKredi.Value = 3;
        dgvDersler.ClearSelection();
    }

    // =========================================================================
    // SEKME 3: DERS KAYDI İŞLEMLERİ (ÖĞRENCİYE DERS ATAMA VE KAYIT SİLME)
    // =========================================================================
    private void KayitListeleriniDoldur()
    {
        // DisplayMember: Kullanıcının ComboBox'ta gördüğü metin ("2026001 - Ahmet Yılmaz").
        // ValueMember  : Seçim yapıldığında arka planda alacağımız sayısal Id değeri.
        // SQLite'ta "||" operatörü metinleri birleştirmek için kullanılır.
        cmbKayitOgrenci.DataSource = Veritabani.Listele(
            "SELECT Id, OgrenciNo || ' - ' || Ad || ' ' || Soyad AS Gorunum FROM Ogrenciler ORDER BY OgrenciNo");
        cmbKayitOgrenci.DisplayMember = "Gorunum";
        cmbKayitOgrenci.ValueMember = "Id";

        cmbKayitDers.DataSource = Veritabani.Listele(
            "SELECT Id, DersKodu || ' - ' || DersAdi AS Gorunum FROM Dersler ORDER BY DersKodu");
        cmbKayitDers.DisplayMember = "Gorunum";
        cmbKayitDers.ValueMember = "Id";
    }

    // DersKayitlari tablosundaki sayısal ID'leri INNER JOIN ile Ogrenciler ve Dersler tablolarıyla birleştirip okunabilir listeler.
    private void DersKayitlariniListele()
    {
        dgvDersKayitlari.DataSource = Veritabani.Listele("""
            SELECT dk.Id,
                   o.OgrenciNo,
                   o.Ad || ' ' || o.Soyad AS Ogrenci,
                   d.DersKodu,
                   d.DersAdi,
                   d.Kredi,
                   dk.KayitTarihi
            FROM DersKayitlari dk
            INNER JOIN Ogrenciler o ON o.Id = dk.OgrenciId
            INNER JOIN Dersler d ON d.Id = dk.DersId
            ORDER BY o.OgrenciNo, d.DersKodu
            """);

        dgvDersKayitlari.Columns["Id"]!.Visible = false;
        dgvDersKayitlari.Columns["OgrenciNo"]!.HeaderText = Ceviri("ColOgrenciNo");
        dgvDersKayitlari.Columns["Ogrenci"]!.HeaderText = Ceviri("ColOgrenci");
        dgvDersKayitlari.Columns["DersKodu"]!.HeaderText = Ceviri("ColDersKodu");
        dgvDersKayitlari.Columns["DersAdi"]!.HeaderText = Ceviri("ColDersAdi");
        dgvDersKayitlari.Columns["Kredi"]!.HeaderText = Ceviri("ColKredi");
        dgvDersKayitlari.Columns["KayitTarihi"]!.HeaderText = Ceviri("ColKayitTarihi");
        dgvDersKayitlari.ClearSelection();
    }

    // Seçilen öğrenciyi seçilen derse kaydeder (aynı öğrenci aynı dersi ikinci kez alamaz).
    private void btnKayitEkle_Click(object? sender, EventArgs e)
    {
        if (cmbKayitOgrenci.SelectedValue == null || cmbKayitDers.SelectedValue == null)
        {
            MessageBox.Show(Ceviri("MsgSecimYapin"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        int ogrId = Convert.ToInt32(cmbKayitOgrenci.SelectedValue);
        int dersId = Convert.ToInt32(cmbKayitDers.SelectedValue);

        // Mükerrer ders kaydı kontrolü:
        int varMi = Veritabani.SayiGetir(
            "SELECT COUNT(1) FROM DersKayitlari WHERE OgrenciId = @o AND DersId = @d",
            ("@o", ogrId), ("@d", dersId));

        if (varMi > 0)
        {
            MessageBox.Show(Ceviri("MsgMukerrerKayit"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Veritabani.KomutCalistir(
            "INSERT INTO DersKayitlari (OgrenciId, DersId, KayitTarihi) VALUES (@o, @d, @t)",
            ("@o", ogrId),
            ("@d", dersId),
            ("@t", DateTime.Now.ToString("dd.MM.yyyy HH:mm")));

        DersKayitlariniListele();
    }

    // Tablodan seçili ders kaydını siler (öğrenci veya dersin kendisine dokunmaz, yalnızca aradaki eşleşmeyi kaldırır).
    private void btnKayitSil_Click(object? sender, EventArgs e)
    {
        if (dgvDersKayitlari.CurrentRow == null)
        {
            MessageBox.Show(Ceviri("MsgSecimYapin"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult onay = MessageBox.Show(
            Ceviri("MsgSilOnay"), Ceviri("MsgOnayBaslik"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (onay == DialogResult.Yes)
        {
            int kayitId = Convert.ToInt32(dgvDersKayitlari.CurrentRow.Cells["Id"].Value);
            Veritabani.KomutCalistir("DELETE FROM DersKayitlari WHERE Id = @id", ("@id", kayitId));
            DersKayitlariniListele();
        }
    }

    // =========================================================================
    // SEKME 4: RAPORLAMA / DÖKÜM ALMA (3 SEÇENEK + TXT KAYDETME)
    // =========================================================================
    // RadioButton seçimi değiştiğinde filtre ComboBox'ını yeni döküm türüne göre günceller.
    private void RaporSecenekDegisti(object? sender, EventArgs e)
    {
        RaporFiltresiniDoldur();
    }

    // Rapor 1'de filtre pasif olur; Rapor 2'de öğrenci listesi, Rapor 3'te "-- Tüm Dersler --" + ders listesi yüklenir.
    private void RaporFiltresiniDoldur()
    {
        if (rbOgrenciListesi.Checked)
        {
            cmbRaporSecim.DataSource = null;
            cmbRaporSecim.Enabled = false;
        }
        else if (rbOgrenciDersleri.Checked)
        {
            cmbRaporSecim.Enabled = true;
            cmbRaporSecim.DataSource = Veritabani.Listele(
                "SELECT Id, OgrenciNo || ' - ' || Ad || ' ' || Soyad AS Gorunum FROM Ogrenciler ORDER BY OgrenciNo");
            cmbRaporSecim.DisplayMember = "Gorunum";
            cmbRaporSecim.ValueMember = "Id";
        }
        else if (rbDersDokumu.Checked)
        {
            cmbRaporSecim.Enabled = true;
            DataTable dt = Veritabani.Listele(
                "SELECT Id, DersKodu || ' - ' || DersAdi AS Gorunum FROM Dersler ORDER BY DersKodu");

            // Tablonun en üstüne (0. sıraya) Id = 0 olan "-- Tüm Dersler --" seçeneğini ekliyoruz.
            DataRow tumu = dt.NewRow();
            tumu["Id"] = 0;
            tumu["Gorunum"] = Ceviri("TumDerslerSecenek");
            dt.Rows.InsertAt(tumu, 0);

            cmbRaporSecim.DataSource = dt;
            cmbRaporSecim.DisplayMember = "Gorunum";
            cmbRaporSecim.ValueMember = "Id";
        }
    }

    // Seçilen döküm türüne göre ilgili SQL rapor sorgusunu çalıştırıp dgvRapor tablosunda gösterir.
    private void btnRaporGoster_Click(object? sender, EventArgs e)
    {
        // 1. Seçenek: Tüm Öğrenci Listesi Dökümü
        // LEFT JOIN kullanıyoruz ki henüz hiç ders almamış öğrenciler bile (0 ders olarak) listede görünsün.
        if (rbOgrenciListesi.Checked)
        {
            dgvRapor.DataSource = Veritabani.Listele("""
                SELECT o.OgrenciNo, o.Ad, o.Soyad, o.Bolum, COUNT(dk.Id) AS DersSayisi
                FROM Ogrenciler o
                LEFT JOIN DersKayitlari dk ON dk.OgrenciId = o.Id
                GROUP BY o.Id
                ORDER BY o.OgrenciNo
                """);

            dgvRapor.Columns["OgrenciNo"]!.HeaderText = Ceviri("ColOgrenciNo");
            dgvRapor.Columns["Ad"]!.HeaderText = Ceviri("ColAd");
            dgvRapor.Columns["Soyad"]!.HeaderText = Ceviri("ColSoyad");
            dgvRapor.Columns["Bolum"]!.HeaderText = Ceviri("ColBolum");
            dgvRapor.Columns["DersSayisi"]!.HeaderText = Ceviri("ColDersSayisi");
        }
        // 2. Seçenek: Seçilen Öğrencinin Aldığı Dersler Dökümü
        else if (rbOgrenciDersleri.Checked)
        {
            if (cmbRaporSecim.SelectedValue == null)
            {
                MessageBox.Show(Ceviri("MsgSecimYapin"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ogrId = Convert.ToInt32(cmbRaporSecim.SelectedValue);
            dgvRapor.DataSource = Veritabani.Listele("""
                SELECT d.DersKodu, d.DersAdi, d.Kredi, dk.KayitTarihi
                FROM DersKayitlari dk
                INNER JOIN Dersler d ON d.Id = dk.DersId
                WHERE dk.OgrenciId = @id
                ORDER BY d.DersKodu
                """, ("@id", ogrId));

            dgvRapor.Columns["DersKodu"]!.HeaderText = Ceviri("ColDersKodu");
            dgvRapor.Columns["DersAdi"]!.HeaderText = Ceviri("ColDersAdi");
            dgvRapor.Columns["Kredi"]!.HeaderText = Ceviri("ColKredi");
            dgvRapor.Columns["KayitTarihi"]!.HeaderText = Ceviri("ColKayitTarihi");
        }
        // 3. Seçenek: Derslerin Dökümü (Id == 0 ise tüm derslerin özeti, belirli bir ders seçiliyse o dersi alan öğrenciler)
        else if (rbDersDokumu.Checked)
        {
            int dersId = cmbRaporSecim.SelectedValue != null ? Convert.ToInt32(cmbRaporSecim.SelectedValue) : 0;

            if (dersId == 0)
            {
                dgvRapor.DataSource = Veritabani.Listele("""
                    SELECT d.DersKodu, d.DersAdi, d.Kredi, COUNT(dk.Id) AS OgrenciSayisi
                    FROM Dersler d
                    LEFT JOIN DersKayitlari dk ON dk.DersId = d.Id
                    GROUP BY d.Id
                    ORDER BY d.DersKodu
                    """);

                dgvRapor.Columns["DersKodu"]!.HeaderText = Ceviri("ColDersKodu");
                dgvRapor.Columns["DersAdi"]!.HeaderText = Ceviri("ColDersAdi");
                dgvRapor.Columns["Kredi"]!.HeaderText = Ceviri("ColKredi");
                dgvRapor.Columns["OgrenciSayisi"]!.HeaderText = Ceviri("ColOgrenciSayisi");
            }
            else
            {
                dgvRapor.DataSource = Veritabani.Listele("""
                    SELECT o.OgrenciNo, o.Ad, o.Soyad, o.Bolum, dk.KayitTarihi
                    FROM DersKayitlari dk
                    INNER JOIN Ogrenciler o ON o.Id = dk.OgrenciId
                    WHERE dk.DersId = @id
                    ORDER BY o.OgrenciNo
                    """, ("@id", dersId));

                dgvRapor.Columns["OgrenciNo"]!.HeaderText = Ceviri("ColOgrenciNo");
                dgvRapor.Columns["Ad"]!.HeaderText = Ceviri("ColAd");
                dgvRapor.Columns["Soyad"]!.HeaderText = Ceviri("ColSoyad");
                dgvRapor.Columns["Bolum"]!.HeaderText = Ceviri("ColBolum");
                dgvRapor.Columns["KayitTarihi"]!.HeaderText = Ceviri("ColKayitTarihi");
            }
        }
    }

    // Ekrandaki dgvRapor tablosunu SaveFileDialog ile kullanıcının seçtiği yere .txt dosyası olarak kaydeder.
    private void btnTxtKaydet_Click(object? sender, EventArgs e)
    {
        if (dgvRapor.Columns.Count == 0)
        {
            MessageBox.Show(Ceviri("MsgRaporBos"), Ceviri("MsgUyariBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // SaveFileDialog: Windows'un standart "Farklı Kaydet" penceresini açar.
        using SaveFileDialog sfd = new SaveFileDialog
        {
            Filter = "Text (*.txt)|*.txt",
            FileName = $"OBS_Dokum_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };

        // Kullanıcı "Kaydet" yerine "İptal"e basarsa metottan çık.
        if (sfd.ShowDialog() != DialogResult.OK) return;

        // StringBuilder: Satırları bellek dostu şekilde tek metinde birleştirir.
        var sb = new StringBuilder();
        sb.AppendLine($"OBS - {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine(new string('-', 70));

        // 1. Sütun başlıklarını "|" ile ayırarak yaz:
        var basliklar = dgvRapor.Columns.Cast<DataGridViewColumn>().Select(c => c.HeaderText);
        sb.AppendLine(string.Join(" | ", basliklar));
        sb.AppendLine(new string('-', 70));

        // 2. Her veri satırındaki hücreleri sırayla yaz:
        foreach (DataGridViewRow satir in dgvRapor.Rows)
        {
            var hucreler = satir.Cells.Cast<DataGridViewCell>().Select(h => h.Value?.ToString() ?? "");
            sb.AppendLine(string.Join(" | ", hucreler));
        }

        // Encoding.UTF8: Türkçe ve Almanca karakterlerin (ğ, ş, ü, ö, ç, ß) düzgün kaydedilmesini sağlar.
        File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
        MessageBox.Show(Ceviri("MsgKaydedildi"), Ceviri("MsgBilgiBaslik"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
