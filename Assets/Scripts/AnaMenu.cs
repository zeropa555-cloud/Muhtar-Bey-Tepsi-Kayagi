// ============================================================================
// Muhtar Bey: Tepsi Kayağı · AnaMenu.cs
// Mekanik: Ana menü: Oyna / Ayarlar / Çıkış ve en iyi puan; Tekrar Oyna ve Karakter Değiştir menüyü
//          atlar.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: kurs sürümünde menü yoktu, oyun direkt
//          başlıyordu; bitmiş bir oyun hissi için.
// ============================================================================

using System.Collections;
using UnityEngine;
using TMPro;

// Bizim ek 7: ana menü (Oyna / Ayarlar / Çıkış, en iyi puan).
// Akış: sahne açılınca ana menü → Oyna → karakter seçimi (Select Canvas) → oyun.
// "Tekrar Oyna" (otomatikSec) ve "Karakter Değiştir" (dogrudanSecim) ana menüyü atlar.
// Awake'te karar veriyoruz: Awake her Start'tan önce çalışır, CharSelectManager.otomatikSec
// henüz sıfırlanmamış olur.
// Ek 10: ayarlar penceresi kendi Canvas'ına taşındı (AyarlarMenusu); buradaki ayar metotları ona aktarır.
public class AnaMenu : MonoBehaviour
{
    [SerializeField] GameObject menuPaneli;       // başlık + düğmeler + arka plan
    [SerializeField] GameObject secimCanvasi;     // Select Canvas
    [SerializeField] TMP_Text enIyiYazisi;

    public static bool dogrudanSecim;   // sonuç ekranı "Karakter Değiştir" → menüyü atla, seçime git

    void Awake()
    {
        bool menuyuAtla = CharSelectManager.otomatikSec || dogrudanSecim;
        dogrudanSecim = false;

        if (menuyuAtla)
        {
            gameObject.SetActive(false);
            return;
        }

        Time.timeScale = 0;              // menüde oyun dursun (ders 58)
        secimCanvasi.SetActive(false);   // önce ana menü, Oyna'ya basınca seçim
        menuPaneli.SetActive(true);
#if UNITY_WEBGL
        // Ek 17: tarayıcıda oyun kapatılamaz (sekmeyi kullanıcı kapatır); Çıkış düğmesini gizle
        var cikis = menuPaneli.transform.Find("Sol Panel/Çıkış Button");
        if (cikis != null) cikis.gameObject.SetActive(false);
#endif
        EnIyiyiYaz();
        MuzikYoneticisi.Menu();          // ek 12
    }

    void OnEnable() { Dil.Degisti += EnIyiyiYaz; }
    void OnDisable() { Dil.Degisti -= EnIyiyiYaz; }

    public void EnIyiyiYaz()
    {
        if (enIyiYazisi != null) enIyiYazisi.text = Dil.Al("en_iyi", PlayerPrefs.GetInt("EnIyiPuan", 0));
    }

    // --- Düğmeler (OnClick, kurulum aracı bağlar) ---
    bool gecisteyiz;

    // Bizim ek 8: önce düğmenin yaylanması görünsün, sonra sol panel sola kayıp çıksın,
    // ardından karakter seçimi gelsin. Coroutine: birkaç kareye yayılan iş (yield = sonraki kareye bekle).
    public void Oyna()
    {
        if (gecisteyiz) return;
        gecisteyiz = true;
        StartCoroutine(OynaGecisi());
    }

    IEnumerator OynaGecisi()
    {
        yield return new WaitForSecondsRealtime(0.15f);   // timeScale 0 iken de bekler
        var sol = menuPaneli.transform.Find("Sol Panel") as RectTransform;
        if (sol != null)
        {
            var giris = sol.GetComponent<MenuGiris>();
            if (giris != null) giris.enabled = false;
            Vector2 bas = sol.anchoredPosition;
            for (float t = 0f; t < 0.3f; t += Time.unscaledDeltaTime)
            {
                float z = t / 0.3f;
                sol.anchoredPosition = bas + new Vector2(-1000f * z * z, 0f);   // hızlanarak çıkar
                yield return null;
            }
            sol.anchoredPosition = bas;
        }
        secimCanvasi.SetActive(true);    // CharSelectManager.Start burada çalışır
        gameObject.SetActive(false);
        gecisteyiz = false;
    }

    public void AyarlariAc() { if (AyarlarMenusu.Ornek != null) AyarlarMenusu.Ornek.Ac(); }

    public void Cikis()
    {
        Application.Quit();   // build'de oyunu kapatır
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // editörde Play'i durdur
#endif
    }

    // Ayarlar penceresindeki düğme/kaydırıcı bağlantıları buraya geliyor; AyarlarMenusu'na aktar
    public void AyarlariKapat() { if (AyarlarMenusu.Ornek != null) AyarlarMenusu.Ornek.Kapat(); }
    public void EnIyiyiSifirla() { if (AyarlarMenusu.Ornek != null) AyarlarMenusu.Ornek.EnIyiyiSifirla(); }
    public void EfektSesiDegisti(float deger) { SesYoneticisi.EfektSesi = deger; }
    public void OrtamSesiDegisti(float deger) { SesYoneticisi.OrtamSesi = deger; }
}
