// ============================================================================
// Muhtar Bey: Tepsi Kayağı · TepsiKayagiBuild.cs
// Mekanik: Editör aracı (Tepsi Kayağı > Build): Windows ve itch.io için WebGL build'ini tek tıkla
//          alır.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: build ayarlarını her seferinde elle yapmamak ve
//          itch.io'ya uygun WebGL çıkarmak için.
// ============================================================================

using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

// Bizim ek 17: tek tıkla build. Menü: Tepsi Kayağı → Build → Windows / Web (WebGL) / İkisi de.
// Önce oyun ayarlarını (ad, şirket, simge, ekran) yazar, sonra build'i proje klasöründeki
// Builds/Windows ve Builds/WebGL içine alır, bitince klasörü açar.
// WebGL ayarları itch.io için: Gzip sıkıştırma + "Decompression Fallback" açık (itch.io dosyaları
// sıkıştırma başlığı olmadan sunuyor; fallback açık değilse oyun tarayıcıda açılmaz), 1280×720 tuval.
public static class TepsiKayagiBuild
{
    const string OyunAdi = "Muhtar Bey - Tepsi Kayağı";   // pencere başlığı (":" Windows klasör adında olamaz)
    const string Sirket = "Muhammed Aliyev";
    const string Surum = "1.0";
    const string Simge = "Assets/Art/UI/rozet_muhtar.png";

    [MenuItem("Tepsi Kayağı/Build/Windows")]
    static void Windows() { if (Hazirla()) Derle(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Builds/Windows/MuhtarBeyTepsiKayagi.exe"); }

    [MenuItem("Tepsi Kayağı/Build/Web (WebGL)")]
    static void Web() { if (Hazirla()) Derle(BuildTarget.WebGL, BuildTargetGroup.WebGL, "Builds/WebGL"); }

    [MenuItem("Tepsi Kayağı/Build/İkisi de")]
    static void IkisiDe()
    {
        if (!Hazirla()) return;
        if (Derle(BuildTarget.StandaloneWindows64, BuildTargetGroup.Standalone, "Builds/Windows/MuhtarBeyTepsiKayagi.exe"))
            Derle(BuildTarget.WebGL, BuildTargetGroup.WebGL, "Builds/WebGL");
    }

    static bool Hazirla()
    {
        // Kaydedilmemiş sahne varsa sor (build kayıtlı sahneyi alır)
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;

        PlayerSettings.companyName = Sirket;
        PlayerSettings.productName = OyunAdi;
        PlayerSettings.bundleVersion = Surum;

        var simge = AssetDatabase.LoadAssetAtPath<Texture2D>(Simge);
        if (simge != null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { simge }, IconKind.Any);

        // Windows: tam ekran pencere, 1920×1080, pencere boyutu değiştirilebilir
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = false;

        // WebGL (itch.io)
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        AssetDatabase.SaveAssets();
        return true;
    }

    static bool Derle(BuildTarget hedef, BuildTargetGroup grup, string yol)
    {
        if (!BuildPipeline.IsBuildTargetSupported(grup, hedef))
        {
            EditorUtility.DisplayDialog("Build modülü yok",
                hedef + " için build modülü kurulu değil.\nUnity Hub → Installs → Unity 6.6 → Add modules → " +
                (hedef == BuildTarget.WebGL ? "Web Build Support" : "Windows Build Support (Mono/IL2CPP)") + " kur, sonra tekrar dene.", "Tamam");
            return false;
        }
        var sahneler = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (sahneler.Length == 0) sahneler = new[] { EditorSceneManager.GetActiveScene().path };

        var secenek = new BuildPlayerOptions { scenes = sahneler, locationPathName = yol, target = hedef, targetGroup = grup, options = BuildOptions.None };
        BuildReport rapor = BuildPipeline.BuildPlayer(secenek);
        var ozet = rapor.summary;
        if (ozet.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Tepsi Kayağı] {hedef} build tamam: {yol} ({ozet.totalSize / (1024 * 1024)} MB, {ozet.totalTime.TotalMinutes:0.0} dk)");
            EditorUtility.RevealInFinder(hedef == BuildTarget.WebGL ? Path.Combine(yol, "index.html") : yol);
            return true;
        }
        Debug.LogError($"[Tepsi Kayağı] {hedef} build başarısız ({ozet.totalErrors} hata). Console'daki kırmızı satırlara bak.");
        return false;
    }
}
