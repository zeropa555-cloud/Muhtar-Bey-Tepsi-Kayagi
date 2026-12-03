// ============================================================================
// Muhtar Bey: Tepsi Kayağı · MenuKarakterHareketi.cs
// Mekanik: Ana menüdeki karakteri yokuşta kayıyor ve tümsekten geçiyor gibi canlandırır.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: menüde oyunun ne olduğunu ilk bakışta göstermek
//          için.
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

// Bizim ek 7b: ana menüdeki karakteri (resimden ayrılmış katman) canlı gösterir. Oyun durukken de
// çalışır (unscaled time). Karakter "Arka Plan Resmi"nin çocuğu olduğu için yavaş kamera hareketi ve
// fare parallax'ı ona da uygulanır; bu script üstüne kendi hareketini ekler:
// 1) Yokuş boyunca ileri-geri kayma, 2) hafif zıplama-sallanma (tepsi tümsekten geçiyor gibi),
// 3) arada bir küçük zıplama, 4) tepsinin arkasından kar tozu.
public class MenuKarakterHareketi : MonoBehaviour
{
    [Header("Kayma")]
    [SerializeField] Vector2 kaymaYonu = new Vector2(-0.88f, -0.47f);   // yokuş aşağı
    [SerializeField] float kaymaMiktari = 14f;      // piksel
    [SerializeField] float kaymaSuresi = 3.4f;      // bir ileri-geri kaç saniye
    [SerializeField] float faz = 0f;                // iki karakter aynı anda oynamasın

    [Header("Sallanma")]
    [SerializeField] float sekmeMiktari = 3f;       // piksel, tümsek hissi
    [SerializeField] float sallanmaAcisi = 1.8f;    // derece

    [Header("Zıplama")]
    [SerializeField] Vector2 ziplamaAraligi = new Vector2(6f, 10f);   // saniye (min, max)
    [SerializeField] float ziplamaYuksekligi = 28f;
    [SerializeField] float ziplamaSuresi = 0.55f;

    [Header("Kar tozu")]
    [SerializeField] RectTransform tozAlani;        // karakterin hemen arkasındaki boş UI objesi
    [SerializeField] Sprite taneResmi;
    [SerializeField] Vector2 tozCikisNoktasi = new Vector2(0.9f, 0.1f);   // karakter resminde (0-1)
    [SerializeField] Vector2 tozYonu = new Vector2(1f, 0.6f);             // geriye ve yukarı
    [SerializeField] float tozSikligi = 28f;        // saniyede tane
    [SerializeField] int tozHavuzu = 40;

    RectTransform rt;
    float sonrakiZiplama, ziplamaBasi = -10f;

    RectTransform[] tozlar;
    Image[] tozResimleri;
    Vector2[] tozHizlari;
    float[] tozOmurleri;
    float tozBirikimi;

    void Start()
    {
        rt = (RectTransform)transform;
        sonrakiZiplama = Time.unscaledTime + Random.Range(2f, ziplamaAraligi.y);
        if (tozAlani != null && taneResmi != null) TozHavuzunuKur();
    }

    void TozHavuzunuKur()
    {
        tozlar = new RectTransform[tozHavuzu];
        tozResimleri = new Image[tozHavuzu];
        tozHizlari = new Vector2[tozHavuzu];
        tozOmurleri = new float[tozHavuzu];
        for (int i = 0; i < tozHavuzu; i++)
        {
            var go = new GameObject("Toz", typeof(RectTransform));
            go.transform.SetParent(tozAlani, false);
            var img = go.AddComponent<Image>();
            img.sprite = taneResmi;
            img.raycastTarget = false;
            img.enabled = false;
            tozlar[i] = (RectTransform)go.transform;
            tozResimleri[i] = img;
        }
    }

    void Update()
    {
        float t = Time.unscaledTime;
        float dt = Time.unscaledDeltaTime;

        // 1) Kayma: sinüsle ileri-geri (yokuş yönünde)
        float k = Mathf.Sin((t + faz) * 2f * Mathf.PI / kaymaSuresi);
        Vector2 konum = kaymaYonu.normalized * k * kaymaMiktari;

        // 2) Tümsek: hızlı küçük sekme + sallanma
        konum.y += Mathf.Abs(Mathf.Sin((t + faz) * 5.3f)) * sekmeMiktari;
        float aci = Mathf.Sin((t + faz) * 2.7f) * sallanmaAcisi;

        // 3) Arada bir zıplama (parabol)
        if (t >= sonrakiZiplama)
        {
            ziplamaBasi = t;
            sonrakiZiplama = t + Random.Range(ziplamaAraligi.x, ziplamaAraligi.y);
        }
        float z = (t - ziplamaBasi) / ziplamaSuresi;
        bool havada = z >= 0f && z <= 1f;
        if (havada)
        {
            konum.y += 4f * z * (1f - z) * ziplamaYuksekligi;
            aci += Mathf.Sin(z * Mathf.PI) * 5f;   // havada tepsi biraz kalkar
        }

        rt.anchoredPosition = konum;
        rt.localRotation = Quaternion.Euler(0f, 0f, aci);

        // 4) Kar tozu: yerdeyken tepsinin arkasından fışkırır
        if (tozlar == null) return;
        if (!havada)
        {
            tozBirikimi += tozSikligi * dt;
            while (tozBirikimi >= 1f) { tozBirikimi -= 1f; TozCikar(konum, aci); }
        }
        for (int i = 0; i < tozlar.Length; i++)
        {
            if (tozOmurleri[i] <= 0f) continue;
            tozOmurleri[i] -= dt;
            tozHizlari[i].y -= 160f * dt;   // yerçekimi
            tozlar[i].anchoredPosition += tozHizlari[i] * dt;
            var c = tozResimleri[i].color;
            c.a = Mathf.Clamp01(tozOmurleri[i] / 0.35f) * 0.9f;
            tozResimleri[i].color = c;
            if (tozOmurleri[i] <= 0f) tozResimleri[i].enabled = false;
        }
    }

    void TozCikar(Vector2 karakterKonumu, float aci)
    {
        for (int i = 0; i < tozlar.Length; i++)
        {
            if (tozOmurleri[i] > 0f) continue;
            // Çıkış noktası: karakter resmindeki oran → yerel piksel, karakterin dönüşü ve kayması eklenir
            Vector2 yerel = Vector2.Scale(tozCikisNoktasi - rt.pivot, rt.rect.size);
            yerel = (Vector2)(Quaternion.Euler(0f, 0f, aci) * yerel) + karakterKonumu;
            tozlar[i].anchoredPosition = yerel + Random.insideUnitCircle * 6f;
            float b = Random.Range(4f, 10f);
            tozlar[i].sizeDelta = new Vector2(b, b);
            tozHizlari[i] = new Vector2(tozYonu.x * Random.Range(40f, 110f), tozYonu.y * Random.Range(40f, 120f));
            tozOmurleri[i] = Random.Range(0.45f, 0.8f);
            tozResimleri[i].color = Color.white;
            tozResimleri[i].enabled = true;
            return;
        }
    }
}
