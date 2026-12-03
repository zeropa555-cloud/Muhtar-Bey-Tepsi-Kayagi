// ============================================================================
// Muhtar Bey: Tepsi Kayağı · IkonYaziDuzeni.cs
// Mekanik: Düğmedeki ikon + yazıyı grup olarak ortalar, yazı değiştikçe yeniden dizer.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: dil değişince yazı genişliği değişip ikon yazıya
//          yapışıyordu; bunu düzeltmek için.
// ============================================================================

using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Bizim ek 10d: düğmedeki ikon + yazıyı bir grup olarak ortalar ve yazı her değiştiğinde yeniden dizer.
// Neden: dil değişince ("Çıkış" → "Quit") ya da sayı büyüyünce ("En iyi: 0" → "Best: 7950") yazının
// genişliği değişiyor; kurulumda bir kez hesaplanan yer artık tutmuyordu (ikon yazıya yapışıyordu).
// Grup, sol kar kapağının (9-dilim kenarı) altına girmez. Yazı genişliği TMP'nin çizdiği gerçek genişlik.
public class IkonYaziDuzeni : MonoBehaviour
{
    [SerializeField] RectTransform ikon;
    [SerializeField] TMP_Text yazi;
    [SerializeField] float boyOrani = 0.5f;       // ikon boyu = yükseklik × bu
    [SerializeField] float boslukOrani = 0.12f;   // ikon ile yazı arası
    [SerializeField] float dikeyKayma = -0.03f;   // kar kapakları üstte; yüzün ortası biraz aşağıda

    RectTransform rt;
    Image img;
    string sonMetin;
    float sonGenislik;

    void Awake()
    {
        rt = (RectTransform)transform;
        img = GetComponent<Image>();
    }

    void OnEnable() { sonMetin = null; }

    void LateUpdate()
    {
        if (ikon == null || yazi == null) return;
        float w = rt.rect.width;
        if (yazi.text == sonMetin && Mathf.Approximately(w, sonGenislik)) return;   // değişiklik yok
        sonMetin = yazi.text;
        sonGenislik = w;
        Duzenle(w, rt.rect.height);
    }

    void Duzenle(float w, float h)
    {
        float kapak = 0f;
        if (img != null && img.sprite != null && img.type == Image.Type.Sliced)
            kapak = img.sprite.border.x / Mathf.Max(0.01f, img.pixelsPerUnitMultiplier);
        float boy = h * boyOrani, bosluk = h * boslukOrani, y = h * dikeyKayma;

        // Önce yazıya kullanabileceği tüm alanı ver, TMP otomatik boyutla sığdırsın, sonra gerçek genişliği ölç
        float alan = Mathf.Max(20f, w - 2f * kapak - boy - bosluk);
        var yrt = yazi.rectTransform;
        yrt.anchorMin = yrt.anchorMax = yrt.pivot = new Vector2(0.5f, 0.5f);
        yrt.sizeDelta = new Vector2(alan, yrt.sizeDelta.y);
        yazi.ForceMeshUpdate();
        float metin = Mathf.Min(yazi.textBounds.size.x, alan);

        float grup = boy + bosluk + metin;
        float bas = Mathf.Max(kapak + 4f, (w - grup) * 0.5f);
        ikon.anchorMin = ikon.anchorMax = new Vector2(0f, 0.5f);
        ikon.sizeDelta = new Vector2(boy, boy);
        ikon.anchoredPosition = new Vector2(bas + boy * 0.5f, y);
        yrt.anchoredPosition = new Vector2(bas + boy + bosluk + metin * 0.5f - w * 0.5f, y);

        var efekt = GetComponent<DugmeEfekti>();
        if (efekt != null) efekt.IkonKonumuDegisti();
    }
}
