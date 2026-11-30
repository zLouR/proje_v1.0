// DataTable sınıfını (tablo yapısını bellekte tutup DataGridView'e bağlamak için) ekliyoruz.
using System.Data;
// Microsoft'un SQLite veritabanı kütüphanesi (SqliteConnection, SqliteCommand, SqliteDataReader).
using Microsoft.Data.Sqlite;

namespace OBS;

// SQLite veritabanı işlemlerini tek bir sınıfta toplayan sade yardımcı sınıf.
// Form1 içindeki tüm SELECT, INSERT, UPDATE ve DELETE işlemleri buradaki 3 kısa metot üzerinden çalışır.
public static class Veritabani
{
    // AppContext.BaseDirectory: Çalışan .exe dosyasının bulunduğu klasörü verir.
    // Veritabanı dosyası bu klasörde "obs.db" adıyla otomatik oluşturulur (ek sunucu kurulumu gerektirmez).
    private static readonly string BaglantiCumlesi =
        $"Data Source={Path.Combine(AppContext.BaseDirectory, "obs.db")};Foreign Keys=True;";

    // Veritabanına yeni ve açık bir bağlantı döndürür.
    // SQLite'ta yabancı anahtar (Foreign Key) ve ON DELETE CASCADE kuralları her bağlantıda PRAGMA ile açılmalıdır.
    private static SqliteConnection BaglantiAc()
    {
        var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open(); // Dosya henüz yoksa SQLite bu satırda obs.db dosyasını diskte oluşturur.

        // "using": Komut nesnesinin işi biter bitmez bellekten otomatik temizlenmesini (Dispose) sağlar.
        using var pragma = baglanti.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();

        return baglanti;
    }

    // Uygulama ilk kez açıldığında gerekli 3 tabloyu oluşturur ("IF NOT EXISTS" mevcut verileri korur).
    public static void TablolariOlustur()
    {
        // """ ... """ (Ham Metin Sabiti): Çok satırlı SQL cümlelerini temiz ve okunabilir yazmamızı sağlar.
        string sql = """
            -- 1. Öğrenciler Tablosu:
            -- PRIMARY KEY AUTOINCREMENT: Her öğrenciye 1, 2, 3... şeklinde benzersiz kimlik verir.
            -- UNIQUE COLLATE NOCASE: Aynı öğrenci numarasının iki kez girilmesini veritabanı seviyesinde engeller.
            CREATE TABLE IF NOT EXISTS Ogrenciler (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                OgrenciNo TEXT NOT NULL UNIQUE COLLATE NOCASE,
                Ad TEXT NOT NULL,
                Soyad TEXT NOT NULL,
                Bolum TEXT NOT NULL,
                Email TEXT NOT NULL DEFAULT ''
            );

            -- 2. Dersler Tablosu:
            CREATE TABLE IF NOT EXISTS Dersler (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                DersKodu TEXT NOT NULL UNIQUE COLLATE NOCASE,
                DersAdi TEXT NOT NULL,
                Kredi INTEGER NOT NULL,
                OgretimUyesi TEXT NOT NULL DEFAULT ''
            );

            -- 3. Ders Kayıtları (Çoka-Çok İlişki Ara Tablosu):
            -- UNIQUE(OgrenciId, DersId): Aynı öğrencinin aynı derse 2 kez kaydedilmesini yasaklar.
            -- ON DELETE CASCADE: Bir öğrenci veya ders silindiğinde bağlı ders kayıtlarını da otomatik siler.
            CREATE TABLE IF NOT EXISTS DersKayitlari (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                OgrenciId INTEGER NOT NULL,
                DersId INTEGER NOT NULL,
                KayitTarihi TEXT NOT NULL,
                UNIQUE(OgrenciId, DersId),
                FOREIGN KEY (OgrenciId) REFERENCES Ogrenciler(Id) ON DELETE CASCADE,
                FOREIGN KEY (DersId) REFERENCES Dersler(Id) ON DELETE CASCADE
            );
            """;

        KomutCalistir(sql);
    }

    // SELECT sorgusunu çalıştırır ve dönen satırları DataGridView / ComboBox'a doğrudan bağlanabilen DataTable olarak döndürür.
    // "params (string Ad, object Deger)[]": İsteğe bağlı 0, 1 veya daha fazla SQL parametresini ("@id", 5) gibi geçmemizi sağlar.
    public static DataTable Listele(string sql, params (string Ad, object Deger)[] parametreler)
    {
        var tablo = new DataTable();

        // "using": Metot bittiğinde (hata çıksa bile) SQLite bağlantısı ve komut otomatik kapanır.
        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = sql;

        // Parametreli sorgu kullanımı SQL Injection güvenlik açığını ve tırnak işareti hatalarını tamamen önler.
        foreach (var p in parametreler)
        {
            komut.Parameters.AddWithValue(p.Ad, p.Deger);
        }

        // ExecuteReader(): SELECT sorgusunun satırlarını baştan sona okumamızı sağlayan okuyucuyu açar.
        using var okuyucu = komut.ExecuteReader();

        // ÖNEMLİ NOT: tablo.Load(okuyucu) kullanmak yerine sütunları ve satırları döngüyle ekliyoruz.
        // Neden? Çünkü JOIN sorgularında (ör. bir öğrenci 3 ders aldığında) aynı OgrenciNo 3 satırda tekrar eder;
        // DataTable.Load() ise SQLite'ın UNIQUE bilgisini kopyalayıp ConstraintException hatası fırlatır!
        for (int i = 0; i < okuyucu.FieldCount; i++)
        {
            tablo.Columns.Add(okuyucu.GetName(i), typeof(object));
        }

        // okuyucu.Read(): Bir sonraki satıra geçer; satır olduğu sürece true döner.
        while (okuyucu.Read())
        {
            object[] satir = new object[okuyucu.FieldCount];
            okuyucu.GetValues(satir); // O satırdaki tüm sütun değerlerini diziye kopyalar.
            tablo.Rows.Add(satir);
        }

        return tablo;
    }

    // Geriye satır döndürmeyen SQL komutlarını (CREATE, INSERT, UPDATE, DELETE) güvenli parametrelerle çalıştırır.
    public static void KomutCalistir(string sql, params (string Ad, object Deger)[] parametreler)
    {
        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = sql;

        foreach (var p in parametreler)
        {
            komut.Parameters.AddWithValue(p.Ad, p.Deger);
        }

        // ExecuteNonQuery(): Komutu çalıştırır (veri listesi döndürmez).
        komut.ExecuteNonQuery();
    }

    // COUNT(1) gibi tek bir sayısal değer döndüren sorguları çalıştırır (örn. mükerrer kayıt kontrolü).
    public static int SayiGetir(string sql, params (string Ad, object Deger)[] parametreler)
    {
        using var baglanti = BaglantiAc();
        using var komut = baglanti.CreateCommand();
        komut.CommandText = sql;

        foreach (var p in parametreler)
        {
            komut.Parameters.AddWithValue(p.Ad, p.Deger);
        }

        // ExecuteScalar(): Sorgunun döndürdüğü ilk satırın ilk hücresini alır.
        return Convert.ToInt32(komut.ExecuteScalar());
    }
}
