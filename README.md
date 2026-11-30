# Öğrenci Bilgi Sistemi (proje_v1.0)

C# Windows Forms (WinForms) ve SQLite kullanılarak geliştirilmiş masaüstü Öğrenci Bilgi Sistemi uygulamasıdır.

## Özellikler
- **Öğrenci Yönetimi:** Öğrenci ekleme, silme ve tablodan seçerek güncelleme.
- **Ders Yönetimi:** Ders ekleme, silme ve tablodan seçerek güncelleme.
- **Ders Kaydı:** Öğrencilere ders atama ve ders kaydı silme.
- **Raporlama / Döküm:** Öğrenci listesi, seçilen öğrencinin aldığı dersler ve ders bazlı döküm alma (ekranda listeleme ve TXT olarak kaydetme).
- **Çoklu Dil Desteği:** Türkçe (`tr-TR`), İngilizce (`en-US`) ve Almanca (`de-DE`) dil seçenekleri (`Properties.Settings` ve `.resx` dosyaları ile).

## Kullanılan Teknolojiler
- C# / .NET Windows Forms
- SQLite (`Microsoft.Data.Sqlite`)

## Çalıştırma
1. `proje_v1.0.sln` dosyasını Visual Studio ile açın.
2. `F5` tuşuna basarak uygulamayı başlatın (`obs.db` veritabanı ve tablolar ilk açılışta otomatik oluşur).
