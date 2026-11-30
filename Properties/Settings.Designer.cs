//------------------------------------------------------------------------------
// Kullanıcı ayarlarını (User-Scoped Settings) yöneten WinForms standart Settings sınıfı.
// Dil seçimi kullanıcının yerel AppData klasöründeki user.config dosyasına kaydedilir;
// böylece program kapatılıp yeniden açıldığında son seçilen dil otomatik hatırlanır.
//------------------------------------------------------------------------------

namespace OBS.Properties;

// ApplicationSettingsBase: .NET WinForms'ta Properties.Settings.Default.Save() mekanizmasını sağlayan temel sınıftır.
[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
[global::System.CodeDom.Compiler.GeneratedCodeAttribute("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "17.0.0.0")]
internal sealed partial class Settings : global::System.Configuration.ApplicationSettingsBase
{
    // Uygulama genelinde tek bir ayar örneği (Singleton) tutulur ve eşzamanlı erişim için Synchronized ile sarılır.
    private static Settings defaultInstance = ((Settings)(global::System.Configuration.ApplicationSettingsBase.Synchronized(new Settings())));

    // Kod içinden "Properties.Settings.Default.Dil" şeklinde erişilen statik özellik.
    public static Settings Default => defaultInstance;

    // [UserScopedSetting]: Bu ayarın kullanıcıya özel ve çalışma zamanında değiştirilip Save() ile kaydedilebilir olduğunu belirtir.
    // [DefaultSettingValue("tr-TR")]: Uygulama ilk kez açıldığında (henüz kullanıcı seçim yapmadıysa) varsayılan dil "tr-TR" olur.
    [global::System.Configuration.UserScopedSettingAttribute()]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Configuration.DefaultSettingValueAttribute("tr-TR")]
    public string Dil
    {
        get => (string)this["Dil"];
        set => this["Dil"] = value;
    }
}
