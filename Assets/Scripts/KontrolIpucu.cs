// ============================================================================
// Muhtar Bey: Tepsi Kayağı · KontrolIpucu.cs
// Mekanik: İlk oyunda kontroller şeridi; kullanılan tuş yeşile döner, öğrenince bir daha çıkmaz
//          (Ayarlar'da "En iyiyi sıfırla" deyince yeniden çıkar).
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: yazı duvarı olmadan kontrolleri oynarken
//          öğretmek için.
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Bizim ek 16: ilk oyunda ekranın altında kontroller şeridi: [←][→] Döndür · [↑] Hızlan · [Space] Zıpla
// · [Esc] Duraklat. Kullanılan tuş zıplar ve yeşile döner (oyuncu öğrendiğini görür).
// Üç ana hareket (döndür, hızlan, zıpla) kullanılınca ya da 9 sn oynanınca söner; bir daha çıkmaz
// (AyarlarMenusu sıfırlayınca "IpucuGosterildi" silinir, şerit yeniden çıkar).
// (PlayerPrefs "IpucuGosterildi"). Puan yazısıyla birlikte oyun başlarken açılır (Score Canvas).
public class KontrolIpucu : MonoBehaviour
{
    [SerializeField] RectTransform sol, sag, yukari, bosluk, esc;
    [SerializeField] float sure = 9f;   // oyun saniyesi (duraklatma sayılmaz)

    static readonly Color Yesil = new Color(0.72f, 1f, 0.72f);
    CanvasGroup grup;
    InputAction hareket, ziplama;
    bool dondu, hizlandi, zipladi, bitiyor;
    float gecen;

    void Awake()
    {
        grup = GetComponent<CanvasGroup>();
        if (grup == null) grup = gameObject.AddComponent<CanvasGroup>();
        grup.blocksRaycasts = false;
        grup.interactable = false;
        hareket = InputSystem.actions.FindAction("Move");
        ziplama = InputSystem.actions.FindAction("Jump");
    }

    void OnEnable()
    {
        if (PlayerPrefs.GetInt("IpucuGosterildi", 0) == 1) { gameObject.SetActive(false); return; }
        dondu = hizlandi = zipladi = bitiyor = false;
        gecen = 0f;
        StartCoroutine(Belir());
    }

    void Update()
    {
        if (bitiyor) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Isaretle(esc);
        if (Time.timeScale <= 0f) return;   // duraklatılmışken sayma
        gecen += Time.unscaledDeltaTime;

        Vector2 v = hareket != null ? hareket.ReadValue<Vector2>() : Vector2.zero;
        if (v.x < -0.5f) { Isaretle(sol); dondu = true; }
        if (v.x > 0.5f) { Isaretle(sag); dondu = true; }
        if (v.y > 0.5f && !hizlandi) { Isaretle(yukari); hizlandi = true; }
        if (ziplama != null && ziplama.WasPressedThisFrame()) { Isaretle(bosluk); zipladi = true; }

        if ((dondu && hizlandi && zipladi) || gecen > sure) StartCoroutine(Bitir());
    }

    void Isaretle(RectTransform tus)
    {
        if (tus == null) return;
        var img = tus.GetComponent<Image>();
        if (img != null && img.color != Yesil) { img.color = Yesil; StartCoroutine(Zipla(tus)); }
    }

    IEnumerator Zipla(RectTransform tus)
    {
        for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
        {
            tus.localScale = Vector3.one * (1f + 0.25f * Mathf.Sin(t / 0.3f * Mathf.PI));
            yield return null;
        }
        tus.localScale = Vector3.one;
    }

    IEnumerator Belir()
    {
        grup.alpha = 0f;
        yield return new WaitForSecondsRealtime(0.4f);
        for (float t = 0f; t < 0.4f; t += Time.unscaledDeltaTime) { grup.alpha = t / 0.4f; yield return null; }
        grup.alpha = 1f;
    }

    IEnumerator Bitir()
    {
        bitiyor = true;
        PlayerPrefs.SetInt("IpucuGosterildi", 1);
        PlayerPrefs.Save();
        yield return new WaitForSecondsRealtime(0.8f);   // son yeşil tuş görünsün
        for (float t = 0f; t < 0.6f; t += Time.unscaledDeltaTime) { grup.alpha = 1f - t / 0.6f; yield return null; }
        gameObject.SetActive(false);
    }
}
