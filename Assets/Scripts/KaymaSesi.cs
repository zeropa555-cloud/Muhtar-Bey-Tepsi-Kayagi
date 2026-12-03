// ============================================================================
// Muhtar Bey: Tepsi Kayağı · KaymaSesi.cs
// Mekanik: Tepsinin karda kayma sesi: yere değince başlar, havada susar, hıza göre yükselir ve
//          incelir.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: hızı sesle de hissettirmek için.
// ============================================================================

using UnityEngine;

// Bizim ek 4: tepsinin karda kayma sesi (döngü). Kar izi (ders 47) ile aynı mantık:
// zemine değince başlar, havaya kalkınca susar. Ses ani kesilmesin diye yavaşça açılıp kısılır,
// hıza göre yükselir ve incelir (hızlı = daha yüksek, daha tiz "şşşş").
// Player'daki AudioSource'u kullanır (Loop açık, Play On Awake açık, başta ses 0).
public class KaymaSesi : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float enYuksekSes = 0.5f;
    [SerializeField] float tamSesHizi = 22f;      // bu hızda ve üstünde ses en yüksek
    [SerializeField] float gecisHizi = 5f;        // açılıp kısılma hızı

    AudioSource kaynak;
    Rigidbody2D rb;
    int zeminTemasi;   // aynı anda kaç zemin parçasına değiyoruz (0 = havada)

    void Start()
    {
        kaynak = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor")) zeminTemasi++;
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Floor")) zeminTemasi = Mathf.Max(0, zeminTemasi - 1);
    }

    void Update()
    {
        if (kaynak == null || rb == null) return;
        float hiz = rb.linearVelocity.magnitude;
        bool kayiyor = zeminTemasi > 0 && Time.timeScale > 0f;   // menü / sonuç ekranında sus
        float hedef = kayiyor ? Mathf.Clamp01(hiz / tamSesHizi) * enYuksekSes * SesYoneticisi.EfektSesi : 0f;   // ek 7: ayar
        // unscaledDeltaTime: oyun durunca (timeScale 0) da kısılabilsin
        kaynak.volume = Mathf.MoveTowards(kaynak.volume, hedef, gecisHizi * Time.unscaledDeltaTime);
        kaynak.pitch = Mathf.Lerp(0.8f, 1.2f, Mathf.Clamp01(hiz / tamSesHizi));
    }
}
