// ============================================================================
// Muhtar Bey: Tepsi Kayağı · ArkaPlanKaydirma.cs
// Mekanik: Katmanlı (parallax) İstanbul silüeti: uzak katman yavaş, yakın katman hızlı kayar,
//          dikeyde kameraya kilitli.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: yokuşa derinlik hissi vermek ve İstanbul
//          temasını hep ekranda tutmak için.
// ============================================================================

using UnityEngine;
using UnityEngine.Rendering;

// Bizim ekimiz (kurs dışı): katmanlı (parallax) arka plan.
// Uzaktaki katman kamerayla neredeyse birlikte gider (yavaş kayıyor gibi görünür), yakındaki daha az
// (daha hızlı kayar) → derinlik hissi. Dikeyde kameraya kilitli: pist 100 birim aşağı insen de
// İstanbul silüeti ekranda aynı yükseklikte kalır.
// Resim yan yana tekrarlanır (SpriteRenderer → Draw Mode: Tiled); kamera bir resim genişliği
// ilerleyince katman bir genişlik atlar, fark edilmez → sonsuz arka plan.
// Ayarları Play'deyken Inspector'dan değiştirip deneyebilirsin (Play'den çıkınca sıfırlanır, değerleri not al).
[ExecuteAlways]
public class ArkaPlanKaydirma : MonoBehaviour
{
    [Tooltip("1 = kamerayla birlikte gider (çok uzak, ör. güneş). 0 = dünyaya sabit (pist gibi). Arası = parallax.")]
    [SerializeField, Range(0f, 1f)] float kaydirmaOrani = 0.8f;

    [Tooltip("Ekranın ortasına göre konum (birim). Kamera 20 birim yüksekliğinde görür: üst kenar +10, alt kenar -10.")]
    [SerializeField] Vector2 ekranKonumu = Vector2.zero;

    [Tooltip("Resmi yan yana tekrarla (güneş gibi tek parça şeylerde kapat).")]
    [SerializeField] bool tekrarla = true;

    float baslangicX;       // katmanın dünya x'i, kamera x = 0 iken
    SpriteRenderer sr;

    void OnEnable()
    {
        sr = GetComponent<SpriteRenderer>();
        // Kamera çizilmeden hemen önce konumla: Cinemachine kamerayı LateUpdate'te taşıdığı için
        // Update/LateUpdate'te yapsaydık bir kare geride kalıp titreyebilirdi.
        RenderPipelineManager.beginCameraRendering += KameraCiziliyor;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= KameraCiziliyor;
    }

    void KameraCiziliyor(ScriptableRenderContext baglam, Camera kamera)
    {
        if (kamera != Camera.main) return;   // Scene görünümünün kamerası katmanları oynatmasın
        Vector3 k = kamera.transform.position;

        // Parallax: kameranın x'inin "kaydirmaOrani" kadarını takip et
        float x = baslangicX + k.x * kaydirmaOrani;

        if (tekrarla && sr != null && sr.sprite != null)
        {
            // Tek resmin genişliği (dünya birimi). Katman kameradan bir genişlikten fazla uzaklaşmasın:
            // tam genişlik kadar atlayınca desen aynı olduğu için atlama görünmez.
            float genislik = sr.sprite.bounds.size.x * transform.lossyScale.x;
            float fark = k.x - x;
            x += Mathf.Round(fark / genislik) * genislik;
        }

        transform.position = new Vector3(x + ekranKonumu.x, k.y + ekranKonumu.y, transform.position.z);
    }
}
