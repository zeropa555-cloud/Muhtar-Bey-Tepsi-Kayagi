// ============================================================================
// Muhtar Bey: Tepsi Kayağı · SesYoneticisi.cs
// Mekanik: Oyunun tüm efekt seslerini tek yerden çalar (Kenney CC0 + kodla üretilen sesler).
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: sesleri tek yerde toplamak, Inspector'dan kolay
//          değiştirmek için.
// ============================================================================

using UnityEngine;

// Bizim ek 4: oyunun sesleri tek yerde. Diğer scriptler FindAnyObjectByType ile bulup çağırır
// (ders 46/48'deki gibi), sesleri Inspector'dan değiştirmek kolay olsun.
// Sesler: Kenney CC0 paketleri + kodla üretilen kayma/vuuş/rüzgar (Assets/Sesler/SES_LISANS.txt).
// AudioSource.PlayOneShot: aynı kaynaktan üst üste birden çok kısa ses çalabilir, birbirini kesmez.
public class SesYoneticisi : MonoBehaviour
{
    [SerializeField] AudioClip taklaSesi;          // vuuş
    [SerializeField] AudioClip[] inisSesleri;      // sert iniş "güm" (her seferinde rastgele biri)
    [SerializeField] AudioClip guclendirmeSesi;    // salep / simit
    [SerializeField] AudioClip kazaSesi;           // tepsi tangırtısı
    [SerializeField] AudioClip bitisCani;          // iskele çanı (bitiş çizgisi)
    [SerializeField] AudioClip kazandinSesi;       // sonuç ekranı, saksafon (yükselen)
    [SerializeField] AudioClip kaybettinSesi;      // sonuç ekranı, saksafon (düşen)
    [SerializeField, Range(0f, 1f)] float efektSesi = 0.8f;   // genel efekt yüksekliği

    [SerializeField] AudioClip dugmeUzerineSesi;   // bizim ek 8: Kenney Interface Sounds (CC0)
    [SerializeField] AudioClip dugmeTikSesi;
    [SerializeField] AudioClip[] yildizSesleri;    // bizim ek 13: do-mi-sol zilleri (Claude üretti)
    [SerializeField] AudioSource ortamKaynagi;     // bizim ek 7: Rüzgâr (ayardaki ortam sesi)
    [SerializeField] float ortamTemelSesi = 0.25f;

    AudioSource kaynak;

    // Bizim ek 7: ayarlar menüsündeki ses seviyeleri (0..1), PlayerPrefs ile bilgisayarda kalıcı.
    // static özellik (property): her yerden SesYoneticisi.EfektSesi diye okunur/yazılır.
    // Değer bir kez okunup akılda tutulur (her karede PlayerPrefs okumamak için); -1 = henüz okunmadı.
    static float efekt = -1f, ortam = -1f, muzik = -1f;
    public static float EfektSesi
    {
        get { if (efekt < 0f) efekt = PlayerPrefs.GetFloat("EfektSesi", 1f); return efekt; }
        set { efekt = value; PlayerPrefs.SetFloat("EfektSesi", value); }
    }
    public static float OrtamSesi
    {
        get { if (ortam < 0f) ortam = PlayerPrefs.GetFloat("OrtamSesi", 1f); return ortam; }
        set { ortam = value; PlayerPrefs.SetFloat("OrtamSesi", value); }
    }

    // Bizim ek 12: müzik sesi (MuzikYoneticisi okur)
    public static float MuzikSesi
    {
        get { if (muzik < 0f) muzik = PlayerPrefs.GetFloat("MuzikSesi", 1f); return muzik; }
        set { muzik = value; PlayerPrefs.SetFloat("MuzikSesi", value); }
    }

    void Awake()
    {
        kaynak = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Ayardan gelen ortam sesini rüzgâra uygula (kaydırıcı oynarken anında duyulsun)
        if (ortamKaynagi != null) ortamKaynagi.volume = ortamTemelSesi * OrtamSesi;
    }

    void Cal(AudioClip ses, float yukseklik)
    {
        if (ses == null || kaynak == null) return;
        kaynak.PlayOneShot(ses, yukseklik * efektSesi * EfektSesi);
    }

    public void DugmeUzerine() { Cal(dugmeUzerineSesi, 0.5f); }
    public void DugmeTik() { Cal(dugmeTikSesi, 0.8f); }
    public void Yildiz(int sira)
    {
        if (yildizSesleri != null && sira >= 0 && sira < yildizSesleri.Length) Cal(yildizSesleri[sira], 0.7f);
    }
    public void Takla() { Cal(taklaSesi, 0.7f); }
    public void Zipla() { Cal(taklaSesi, 0.35f); }   // bizim ek 6: hafif vuuş
    public void Guclendirme() { Cal(guclendirmeSesi, 0.9f); }
    public void Kaza() { Cal(kazaSesi, 1f); }
    public void BitisCizgisi() { Cal(bitisCani, 0.9f); }
    public void Sonuc(bool kazandi) { Cal(kazandi ? kazandinSesi : kaybettinSesi, 1f); }

    // siddet 0..1: ne kadar sert indiyse o kadar yüksek
    public void Inis(float siddet)
    {
        if (inisSesleri == null || inisSesleri.Length == 0) return;
        Cal(inisSesleri[Random.Range(0, inisSesleri.Length)], Mathf.Lerp(0.4f, 1f, siddet));
    }
}
