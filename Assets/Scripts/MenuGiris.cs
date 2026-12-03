// ============================================================================
// Muhtar Bey: Tepsi Kayağı · MenuGiris.cs
// Mekanik: Menü açılınca başlık yukarıdan, düğmeler soldan sırayla içeri girer.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: menüye akıcı bir giriş animasyonu vermek için.
// ============================================================================

using UnityEngine;

// Bizim ek 8: menü açılınca çocuklar sırayla içeri girer: adında "Başlık" geçenler yukarıdan
// düşer, diğerleri (düğmeler) soldan kayar. "Ease out back": hedefi biraz geçip geri oturur.
public class MenuGiris : MonoBehaviour
{
    [SerializeField] float aralik = 0.08f;   // her çocuk arasındaki gecikme
    [SerializeField] float sure = 0.5f;
    [SerializeField] float baslangicGecikmesi = 0.15f;

    RectTransform[] cocuklar;
    Vector2[] temel, uzak;
    float bas;
    bool bitti;

    void Awake()
    {
        int n = transform.childCount;
        cocuklar = new RectTransform[n];
        temel = new Vector2[n];
        uzak = new Vector2[n];
        for (int i = 0; i < n; i++)
        {
            cocuklar[i] = (RectTransform)transform.GetChild(i);
            temel[i] = cocuklar[i].anchoredPosition;
            uzak[i] = cocuklar[i].name.Contains("Başlık") ? new Vector2(0f, 300f) : new Vector2(-800f, 0f);
        }
    }

    void OnEnable()
    {
        bas = Time.unscaledTime + baslangicGecikmesi;
        bitti = false;
        Uygula();
    }

    void Update()
    {
        if (!bitti) Uygula();
    }

    void Uygula()
    {
        bitti = true;
        for (int i = 0; i < cocuklar.Length; i++)
        {
            float z = Mathf.Clamp01((Time.unscaledTime - bas - i * aralik) / sure);
            if (z < 1f) bitti = false;
            float e = GeriTasma(z);
            cocuklar[i].anchoredPosition = Vector2.LerpUnclamped(temel[i] + uzak[i], temel[i], e);
        }
    }

    static float GeriTasma(float x)   // easeOutBack
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float u = x - 1f;
        return 1f + c3 * u * u * u + c1 * u * u;
    }
}
