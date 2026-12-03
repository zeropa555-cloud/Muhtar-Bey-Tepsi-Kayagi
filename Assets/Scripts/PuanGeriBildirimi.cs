// ============================================================================
// Muhtar Bey: Tepsi Kayağı · PuanGeriBildirimi.cs
// Mekanik: Karakterin üstünde "+100", "x2!", "Temiz iniş +50" gibi uçan yazılar oluşturur.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: takla ve inişleri oyuncuya anında ödüllendirmek
//          için.
// ============================================================================

using UnityEngine;
using TMPro;

// Bizim ek 5: Kerem'in üstünde uçan puan yazısı ("+100", "+200 x2!", "Temiz iniş +50").
// Dünyada duran bir TextMeshPro (UI değil) oluşturur; yazı Kerem'i takip ederek yukarı süzülür,
// solup kaybolur. Font ve malzemesi puan yazısıyla aynı (Paytone One, dış çizgi + gölge).
public class PuanGeriBildirimi : MonoBehaviour
{
    [SerializeField] TMP_FontAsset font;          // kurulum aracı bağlar
    [SerializeField] float yaziBoyu = 12f;        // dünya uzayında font boyutu
    [SerializeField] float baslangicYuksekligi = 3f;
    [SerializeField] float omur = 1f;             // saniye

    // sure verilmezse (ya da 0'dan küçükse) varsayılan ömür
    public void Goster(string metin, Color renk, float sure = -1f)
    {
        var go = new GameObject("Puan Balonu");
        var t = go.AddComponent<TextMeshPro>();
        if (font != null) t.font = font;
        t.text = metin;
        t.fontSize = yaziBoyu;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.color = renk;
        t.sortingOrder = 20;   // Kerem'in (10) ve parçacıkların (15) önünde

        var balon = go.AddComponent<PuanBalonu>();
        balon.Baslat(transform, baslangicYuksekligi, sure > 0f ? sure : omur);
    }
}
