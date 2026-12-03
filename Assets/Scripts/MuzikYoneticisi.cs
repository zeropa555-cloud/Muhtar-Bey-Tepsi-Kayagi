// ============================================================================
// Muhtar Bey: Tepsi Kayağı · MuzikYoneticisi.cs
// Mekanik: Menüde sakin, kayarken tempolu müzik; aralarında yumuşak geçiş, sahne yenilenince
//          kesilmez.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: oyunun özgün müziğini durumlara göre çalmak
//          için.
// ============================================================================

using UnityEngine;

// Bizim ek 12: oyunun müziği. Menüde sakin parça, kayarken tempolu parça; aralarında yumuşak geçiş
// (iki AudioSource: biri kısılırken öbürü açılır = crossfade). Duraklatınca müzik kısılır,
// sonuç ekranında susar (saksafon duyulsun), 3 sn sonra menü müziği geri gelir.
// DontDestroyOnLoad: sahne yeniden yüklenince (Tekrar Oyna) obje silinmez, müzik kesilmeden devam eder.
// Sahnede ikinci bir kopya oluşursa (yeniden yüklenen sahnedeki) kendini siler.
// Zaman: unscaled (oyun durukken de geçiş olsun). Ses = parça sesi × ayarlardaki Müzik sesi.
public class MuzikYoneticisi : MonoBehaviour
{
    public static MuzikYoneticisi Ornek { get; private set; }

    [SerializeField] AudioClip menuMuzigi;
    [SerializeField] AudioClip oyunMuzigi;
    [SerializeField, Range(0f, 1f)] float menuSesi = 0.55f;
    [SerializeField, Range(0f, 1f)] float oyunSesi = 0.45f;
    [SerializeField] float gecisSuresi = 1.2f;   // saniye

    readonly AudioSource[] kaynak = new AudioSource[2];
    readonly float[] ses = new float[2];
    readonly float[] hedef = new float[2];
    int aktif;
    float kisma = 1f, hedefKisma = 1f;
    float sonucBitis = -1f;

    void Awake()
    {
        if (Ornek != null && Ornek != this) { Destroy(gameObject); return; }
        Ornek = this;
        DontDestroyOnLoad(gameObject);
        for (int i = 0; i < 2; i++)
        {
            kaynak[i] = gameObject.AddComponent<AudioSource>();
            kaynak[i].loop = true;
            kaynak[i].playOnAwake = false;
            kaynak[i].volume = 0f;
        }
    }

    // --- Diğer scriptler çağırır ---
    public static void Menu() { if (Ornek != null) Ornek.Gec(Ornek.menuMuzigi, Ornek.menuSesi); }
    public static void Oyun() { if (Ornek != null) Ornek.Gec(Ornek.oyunMuzigi, Ornek.oyunSesi); }
    public static void Kis(bool kis) { if (Ornek != null) Ornek.hedefKisma = kis ? 0.35f : 1f; }
    public static void Sonuc()
    {
        if (Ornek == null) return;
        Ornek.Gec(null, 0f);
        Ornek.sonucBitis = Time.unscaledTime + 3f;
    }

    void Gec(AudioClip parca, float seviye)
    {
        sonucBitis = -1f;
        hedefKisma = 1f;
        var a = kaynak[aktif];
        if (parca != null && a.clip == parca && a.isPlaying) { hedef[aktif] = seviye; return; }   // zaten çalıyor
        hedef[aktif] = 0f;                     // çalanı kıs
        if (parca == null) return;
        aktif = 1 - aktif;                     // öbür kaynakta yenisini başlat
        var b = kaynak[aktif];
        b.clip = parca;
        b.time = 0f;
        b.Play();
        ses[aktif] = 0f;
        hedef[aktif] = seviye;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (sonucBitis > 0f && Time.unscaledTime > sonucBitis) Menu();
        kisma = Mathf.MoveTowards(kisma, hedefKisma, dt * 2f);
        float ayar = SesYoneticisi.MuzikSesi;
        for (int i = 0; i < 2; i++)
        {
            ses[i] = Mathf.MoveTowards(ses[i], hedef[i], dt / gecisSuresi);
            kaynak[i].volume = ses[i] * kisma * ayar;
            if (ses[i] <= 0f && hedef[i] <= 0f && kaynak[i].isPlaying) kaynak[i].Stop();
        }
    }
}
