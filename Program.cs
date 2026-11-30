namespace OBS;

// Uygulamanın başlangıç noktasını (Main metodunu) barındıran sınıf.
// "static" tanımlandığı için bu sınıftan new Program() ile nesne üretmeye gerek kalmaz.
internal static class Program
{
    // [STAThread]: WinForms arayüz bileşenleri ve SaveFileDialog (dosya kaydetme penceresi)
    // Windows'un tek iş parçacıklı COM yapısını kullandığı için bu nitelik zorunludur.
    [STAThread]
    private static void Main()
    {
        // .NET WinForms standart başlangıç ayarlarını (yüksek DPI ölçekleme, modern görsel stiller, varsayılan font) açar.
        ApplicationConfiguration.Initialize();

        // Program her açıldığında obs.db dosyasını ve 3 tabloyu kontrol eder; yoksa otomatik oluşturur, varsa dokunmaz.
        Veritabani.TablolariOlustur();

        // Ana pencereyi (Form1) ekranda açar ve kullanıcı kapatana kadar tıklama/yazma olaylarını dinler.
        Application.Run(new Form1());
    }
}
