// ============================================================================
// Muhtar Bey: Tepsi Kayağı · UIKarYagisi.cs
// Mekanik: Menüde arayüzün üstünde yağan kar (oyun dururken de çalışan UI taneleri).
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: parçacık sistemi Overlay Canvas'ta görünmediği
//          için kış havasını menüye taşımak amacıyla.
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

// Bizim ek 7: menüde arayüzün üstünde yağan kar. Parçacık sistemi (ParticleSystem) Overlay Canvas'ın
// üstünde görünmediği ve oyun durunca (timeScale 0) donduğu için kar tanelerini küçük UI resimleri
// olarak kendimiz hareket ettiriyoruz (unscaled time).
public class UIKarYagisi : MonoBehaviour
{
    [SerializeField] Sprite taneResmi;            // yuvarlak (Knob) — kurulum aracı bağlar
    [SerializeField] int taneSayisi = 70;
    [SerializeField] Vector2 boyut = new Vector2(5f, 14f);        // piksel (min, max)
    [SerializeField] Vector2 dusmeHizi = new Vector2(35f, 110f);  // piksel/sn (min, max)

    RectTransform alan;
    RectTransform[] taneler;
    float[] hizlar;
    float[] salinimlar;

    void Start()
    {
        alan = (RectTransform)transform;
        taneler = new RectTransform[taneSayisi];
        hizlar = new float[taneSayisi];
        salinimlar = new float[taneSayisi];
        for (int i = 0; i < taneSayisi; i++)
        {
            var go = new GameObject("Kar", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            var img = go.AddComponent<Image>();
            img.sprite = taneResmi;
            img.raycastTarget = false;   // düğmelere tıklamayı engellemesin
            float b = Random.Range(boyut.x, boyut.y);
            img.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.55f, 0.95f, (b - boyut.x) / (boyut.y - boyut.x)));
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(b, b);
            taneler[i] = rt;
            hizlar[i] = Mathf.Lerp(dusmeHizi.x, dusmeHizi.y, (b - boyut.x) / (boyut.y - boyut.x));   // büyük = yakın = hızlı
            salinimlar[i] = Random.Range(0f, 10f);
            rt.anchoredPosition = RastgeleNokta(true);
        }
    }

    Vector2 RastgeleNokta(bool heryerde)
    {
        Rect r = alan.rect;
        float x = Random.Range(r.xMin, r.xMax);
        float y = heryerde ? Random.Range(r.yMin, r.yMax) : r.yMax + 20f;
        return new Vector2(x, y);
    }

    void Update()
    {
        if (taneler == null) return;
        float dt = Time.unscaledDeltaTime;
        float t = Time.unscaledTime;
        Rect r = alan.rect;
        for (int i = 0; i < taneler.Length; i++)
        {
            var p = taneler[i].anchoredPosition;
            p.y -= hizlar[i] * dt;
            p.x += Mathf.Sin(t * 0.8f + salinimlar[i]) * 20f * dt;   // hafif savrulma
            if (p.y < r.yMin - 20f) p = RastgeleNokta(false);
            taneler[i].anchoredPosition = p;
        }
    }
}
