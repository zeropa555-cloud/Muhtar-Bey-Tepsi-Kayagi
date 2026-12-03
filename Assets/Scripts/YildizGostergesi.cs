// ============================================================================
// Muhtar Bey: Tepsi Kayağı · YildizGostergesi.cs
// Mekanik: Sonuç kartındaki 3 yıldız sırayla dolar: büyüyerek oturur, parlar, her yıldızda daha tiz
//          zil.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: puanı 1-3 yıldızla anlaşılır bir hedefe çevirmek
//          için.
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Bizim ek 13: sonuç kartındaki 3 yıldız. Kazanılan yıldızlar sırayla dolar: büyükten "pat" diye
// oturur, arkasında parıltı açılıp söner, her yıldızda bir öncekinden tiz bir zil (do-mi-sol).
// Oyun durmuşken (timeScale 0) çalışsın diye WaitForSecondsRealtime ve unscaledDeltaTime.
public class YildizGostergesi : MonoBehaviour
{
    [SerializeField] Image[] dolular;      // her yuvadaki altın yıldız (başta gizli)
    [SerializeField] Image[] piriltilar;   // her yuvadaki parıltı (başta gizli)

    void Sifirla()
    {
        foreach (var d in dolular) if (d != null) d.gameObject.SetActive(false);
        foreach (var p in piriltilar) if (p != null) p.gameObject.SetActive(false);
    }

    public void Goster(int adet)
    {
        StopAllCoroutines();
        Sifirla();
        StartCoroutine(Doldur(Mathf.Clamp(adet, 0, dolular.Length)));
    }

    IEnumerator Doldur(int adet)
    {
        yield return new WaitForSecondsRealtime(0.45f);   // kart açılış animasyonu bitsin
        var ses = FindAnyObjectByType<SesYoneticisi>();
        for (int i = 0; i < adet; i++)
        {
            StartCoroutine(Pat(i));
            if (ses != null) ses.Yildiz(i);
            yield return new WaitForSecondsRealtime(0.38f);
        }
    }

    IEnumerator Pat(int i)
    {
        var d = dolular[i].rectTransform;
        var p = i < piriltilar.Length ? piriltilar[i] : null;
        d.gameObject.SetActive(true);
        if (p != null) p.gameObject.SetActive(true);
        const float sure = 0.4f;
        for (float t = 0f; t < sure; t += Time.unscaledDeltaTime)
        {
            float z = t / sure;
            d.localScale = Vector3.one * Mathf.LerpUnclamped(1.8f, 1f, GeriTasma(z));
            if (p != null)
            {
                p.rectTransform.localScale = Vector3.one * (0.6f + 1.2f * z);
                p.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 90f * z);
                p.color = new Color(1f, 1f, 1f, 1f - z);
            }
            yield return null;
        }
        d.localScale = Vector3.one;
        if (p != null) p.gameObject.SetActive(false);
    }

    static float GeriTasma(float x)   // easeOutBack: hedefi biraz geçip oturur
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float u = x - 1f;
        return 1f + c3 * u * u * u + c1 * u * u;
    }
}
