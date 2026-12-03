// ============================================================================
// Muhtar Bey: Tepsi Kayağı · AyarlarMenusu.cs
// Mekanik: Ayarlar penceresi: müzik / efekt / ortam ses kaydırıcıları, dil seçimi, en iyiyi
//          sıfırlama (rekorlar, yıldızlar, en uzak mesafe ve kontrol ipucu); menüden ve
//          duraklatmadan açılır.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: oyuncunun sesi ve dili kendisi ayarlayabilsin
//          diye.
// ============================================================================

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Bizim ek 10: ayarlar penceresi artık kendi Canvas'ında ("Settings Canvas", sıra 5): hem ana menüden
// hem duraklatma ekranından açılır. Ses kaydırıcıları, dil seçimi (Türkçe / English), en iyiyi sıfırla.
// Ornek: sahnedeki tek ayarlar menüsü (basit "singleton"), başka scriptler AyarlarMenusu.Ornek.Ac() der.
public class AyarlarMenusu : MonoBehaviour
{
    public static AyarlarMenusu Ornek { get; private set; }
    public static bool Acik => Ornek != null && Ornek.panel != null && Ornek.panel.activeSelf;

    [SerializeField] GameObject panel;
    [SerializeField] Slider efektSlider;
    [SerializeField] Slider ortamSlider;
    [SerializeField] Slider muzikSlider;      // ek 12
    [SerializeField] TMP_Text sifirlaYazisi;
    [SerializeField] Image turkceDugmesi;
    [SerializeField] Image ingilizceDugmesi;
    [SerializeField] Sprite seciliResim;     // turuncu düğme
    [SerializeField] Sprite normalResim;     // krem düğme

    static readonly Color Kahve = new Color(0.45f, 0.25f, 0.12f);
    float onayBitis;

    void Awake()
    {
        Ornek = this;
        if (panel != null) panel.SetActive(false);
    }

    void OnDestroy()
    {
        if (Ornek == this) Ornek = null;
    }

    public void Ac()
    {
        if (efektSlider != null) efektSlider.SetValueWithoutNotify(SesYoneticisi.EfektSesi);
        if (ortamSlider != null) ortamSlider.SetValueWithoutNotify(SesYoneticisi.OrtamSesi);
        if (muzikSlider != null) muzikSlider.SetValueWithoutNotify(SesYoneticisi.MuzikSesi);
        DilDugmeleriniGuncelle();
        panel.SetActive(true);
    }

    public void Kapat()
    {
        OnayiIptalEt();
        panel.SetActive(false);
        PlayerPrefs.Save();   // ses ayarlarını diske yaz
    }

    public void EfektSesiDegisti(float deger) { SesYoneticisi.EfektSesi = deger; }
    public void OrtamSesiDegisti(float deger) { SesYoneticisi.OrtamSesi = deger; }
    public void MuzikSesiDegisti(float deger) { SesYoneticisi.MuzikSesi = deger; }

    // --- Dil ---
    public void TurkceSec() { Dil.Ayarla("tr"); DilDugmeleriniGuncelle(); }
    public void IngilizceSec() { Dil.Ayarla("en"); DilDugmeleriniGuncelle(); }

    void DilDugmeleriniGuncelle()
    {
        Isaretle(turkceDugmesi, Dil.Kod == "tr");
        Isaretle(ingilizceDugmesi, Dil.Kod == "en");
    }

    void Isaretle(Image img, bool secili)
    {
        if (img == null) return;
        if (seciliResim != null && normalResim != null) img.sprite = secili ? seciliResim : normalResim;
        var t = img.GetComponentInChildren<TMP_Text>(true);
        if (t != null) t.color = secili ? Color.white : Kahve;
    }

    // --- En iyiyi sıfırla (ek 9): ilk basış "Emin misin?", 3 sn içinde ikinci basış siler ---
    public void EnIyiyiSifirla()
    {
        if (sifirlaYazisi == null) { Sil(); return; }
        if (onayBitis <= 0f)
        {
            sifirlaYazisi.text = Dil.Al("emin_misin");
            onayBitis = Time.unscaledTime + 3f;
            return;
        }
        Sil();
        onayBitis = 0f;
        sifirlaYazisi.text = Dil.Al("sifirlandi");
        StartCoroutine(MetniGeriAl());
    }

    void Sil()
    {
        PlayerPrefs.DeleteKey("EnIyiPuan");
        for (int k = 0; k < 2; k++)   // ek 13: karakter başına kayıtlar da
        {
            PlayerPrefs.DeleteKey("EnIyiPuan_" + k);
            PlayerPrefs.DeleteKey("Yildiz_" + k);
            PlayerPrefs.DeleteKey("EnUzak_" + k);   // ek 14
        }
        PlayerPrefs.DeleteKey("IpucuGosterildi");   // ek 16: sıfırlayınca kontrol ipucu da baştan çıksın
        PlayerPrefs.Save();
        var ana = FindAnyObjectByType<AnaMenu>();
        if (ana != null) ana.EnIyiyiYaz();
    }

    IEnumerator MetniGeriAl()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        if (sifirlaYazisi != null && onayBitis <= 0f) sifirlaYazisi.text = Dil.Al("sifirla");
    }

    void OnayiIptalEt()
    {
        onayBitis = 0f;
        if (sifirlaYazisi != null) sifirlaYazisi.text = Dil.Al("sifirla");
    }

    void Update()
    {
        if (onayBitis > 0f && Time.unscaledTime > onayBitis) OnayiIptalEt();
    }
}
