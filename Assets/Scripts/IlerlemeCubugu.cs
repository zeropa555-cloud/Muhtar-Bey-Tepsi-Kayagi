// ============================================================================
// Muhtar Bey: Tepsi Kayağı · IlerlemeCubugu.cs
// Mekanik: Ekranın üstünde iskeleye ne kadar kaldığını gösteren çubuk; karakter rozeti ve en uzak
//          mesafe bayrağı.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: oyuncu hedefe ne kadar yaklaştığını ve kendi
//          rekorunu görsün diye.
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Bizim ek 14: ekranın üstünde iskeleye ne kadar kaldığını gösteren çubuk.
// İlerleme = oyuncunun yatay konumu başlangıç ile bitiş çizgisi arasında nerede (0..1, InverseLerp).
// Seçilen karakterin yüz rozeti çubukta kayar, arkasında buz mavisi dolgu ilerler.
// Altın bayrak: bu karakterle şimdiye kadar en uzağa gidilen yer (PlayerPrefs "EnUzak_0/1").
// Bayrak geçilince bir kez zıplar ve zil çalar. Kayıt koşu bitince (SonucEkrani → Kaydet).
public class IlerlemeCubugu : MonoBehaviour
{
    [SerializeField] RectTransform dolgu;      // Alan içinde, sağ kenarı ilerlemeye göre uzar
    [SerializeField] RectTransform rozet;
    [SerializeField] Image rozetResmi;
    [SerializeField] Sprite keremRozeti;
    [SerializeField] Sprite muhtarRozeti;
    [SerializeField] RectTransform bayrak;
    [SerializeField] Transform oyuncu;
    [SerializeField] Transform bitis;

    float baslangicX, enIyi, buKosu;
    int karakter;
    bool gecti;

    void OnEnable()
    {
        // Puan yazısıyla birlikte oyun başlarken açılır: oyuncu tam başlangıçta
        if (oyuncu != null) baslangicX = oyuncu.position.x;
        karakter = Mathf.Max(0, CharSelectManager.SonSecim);
        if (rozetResmi != null) rozetResmi.sprite = karakter == 1 ? muhtarRozeti : keremRozeti;
        enIyi = PlayerPrefs.GetFloat("EnUzak_" + karakter, 0f);
        buKosu = 0f;
        gecti = false;
        if (bayrak != null)
        {
            bayrak.gameObject.SetActive(enIyi > 0.02f && enIyi < 0.995f);
            bayrak.anchorMin = new Vector2(enIyi, bayrak.anchorMin.y);
            bayrak.anchorMax = new Vector2(enIyi, bayrak.anchorMax.y);
            bayrak.localScale = Vector3.one;
        }
        Uygula(0f);
    }

    void Update()
    {
        if (oyuncu == null || bitis == null) return;
        float p = Mathf.Clamp01(Mathf.InverseLerp(baslangicX, bitis.position.x, oyuncu.position.x));
        buKosu = Mathf.Max(buKosu, p);
        Uygula(p);

        if (!gecti && bayrak != null && bayrak.gameObject.activeSelf && p > enIyi)
        {
            gecti = true;   // rekor mesafe aşıldı
            StartCoroutine(Zipla());
            var ses = FindAnyObjectByType<SesYoneticisi>();
            if (ses != null) ses.Yildiz(0);
        }
    }

    void Uygula(float p)
    {
        if (dolgu != null) dolgu.anchorMax = new Vector2(p, 1f);
        if (rozet != null) rozet.anchorMin = rozet.anchorMax = new Vector2(p, 0.5f);
    }

    public void Kaydet()
    {
        if (buKosu <= enIyi) return;
        PlayerPrefs.SetFloat("EnUzak_" + karakter, buKosu);
        PlayerPrefs.Save();
    }

    IEnumerator Zipla()
    {
        for (float t = 0f; t < 0.45f; t += Time.unscaledDeltaTime)
        {
            float z = t / 0.45f;
            bayrak.localScale = Vector3.one * (1f + 0.6f * Mathf.Sin(z * Mathf.PI) * (1f - z * 0.5f));
            yield return null;
        }
        bayrak.localScale = Vector3.one;
    }
}
