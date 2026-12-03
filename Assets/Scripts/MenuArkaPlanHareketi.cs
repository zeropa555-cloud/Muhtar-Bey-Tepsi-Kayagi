// ============================================================================
// Muhtar Bey: Tepsi Kayağı · MenuArkaPlanHareketi.cs
// Mekanik: Ana menü resmini yavaş yakınlaştırma (Ken Burns) ve fare parallax'ıyla canlandırır.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: menüyü durağan bir resim olmaktan çıkarmak için.
// ============================================================================

using UnityEngine;
using UnityEngine.InputSystem;

// Bizim ek 7: ana menü arka plan resmini canlı gösterir (oyun duruyorken de çalışır: unscaled time).
// 1) Ken Burns: çok yavaş yakınlaşıp uzaklaşır ve hafifçe kayar.
// 2) Fare parallax'ı: fareyi oynatınca resim birkaç piksel ters yöne kayar, derinlik hissi.
public class MenuArkaPlanHareketi : MonoBehaviour
{
    [SerializeField] float temelOlcek = 1.1f;      // kenarlar görünmesin diye biraz büyük başla
    [SerializeField] float olcekSalinimi = 0.04f;  // ne kadar yakınlaşıp uzaklaşsın
    [SerializeField] float salinimSuresi = 24f;    // bir tur kaç saniye
    [SerializeField] Vector2 kaymaMiktari = new Vector2(18f, 8f);   // piksel
    [SerializeField] float fareEtkisi = 14f;       // piksel

    RectTransform rt;
    Vector2 fareKaymasi;

    void Awake()
    {
        rt = (RectTransform)transform;
    }

    void Update()
    {
        float t = Time.unscaledTime;
        float olcek = temelOlcek + olcekSalinimi * Mathf.Sin(t * 2f * Mathf.PI / salinimSuresi);
        rt.localScale = Vector3.one * olcek;

        Vector2 hedefFare = Vector2.zero;
        if (Mouse.current != null)
        {
            Vector2 p = Mouse.current.position.ReadValue();
            hedefFare = new Vector2(p.x / Screen.width - 0.5f, p.y / Screen.height - 0.5f) * -2f * fareEtkisi;
        }
        fareKaymasi = Vector2.Lerp(fareKaymasi, hedefFare, 3f * Time.unscaledDeltaTime);

        Vector2 kayma = new Vector2(Mathf.Sin(t / 17f) * kaymaMiktari.x, Mathf.Cos(t / 23f) * kaymaMiktari.y);
        rt.anchoredPosition = kayma + fareKaymasi;
    }
}
