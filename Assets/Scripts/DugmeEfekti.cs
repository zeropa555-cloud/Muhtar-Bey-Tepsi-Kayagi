// ============================================================================
// Muhtar Bey: Tepsi Kayağı · DugmeEfekti.cs
// Mekanik: Düğme hissi: üstüne gelince büyüme ve ses, basınca ezilme, bekleyen ana düğmede nefes
//          alma.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: menülerin canlı ve tıklanabilir hissettirmesi
//          için.
// ============================================================================

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Bizim ek 8: düğmelere "his" verir (oyun durukken de çalışır: unscaled time).
// Üstüne gelince: büyür + yaylanır + "tık" sesi, ikon kendi hareketini yapar.
// Basınca: ezilir (küçülür, biraz basıklaşır). Bırakınca: yayla eski hâline döner, "klik" sesi.
// Nefes Al: düğme beklerken hafifçe büyüyüp küçülür (Oyna gibi ana düğmeler için).
// IPointer... arayüzleri: Unity'nin olay sistemi fare/dokunma olaylarını bu metotlara gönderir.
public class DugmeEfekti : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public enum IkonHareketi { Yok, Don, Ittir, Zipla }

    [SerializeField] RectTransform ikon;
    [SerializeField] IkonHareketi ikonHareketi = IkonHareketi.Yok;
    [SerializeField] float donusAcisi = 180f;     // Don: üstüne her gelişte bu kadar döner
    [SerializeField] float ittirYonu = 1f;        // Ittir: +1 sağa, -1 sola dürter
    [SerializeField] bool nefesAl;

    [SerializeField] float ustundeOlcek = 1.06f;
    [SerializeField] float basiliOlcek = 0.92f;
    [SerializeField] float yayGucu = 320f;        // büyük = daha hızlı
    [SerializeField] float sonum = 16f;           // küçük = daha çok yaylanır

    static SesYoneticisi ses;

    Button btn;
    Vector3 temelOlcek;
    float olcek = 1f, olcekHizi;
    bool ustunde, basili;
    Vector2 sonKayma;   // ikona en son eklediğimiz kayma (her karede geri alıp yenisini ekleriz)
    float ikonAci, ikonHedefAci, ziplamaBasi = -10f;

    void Awake()
    {
        btn = GetComponent<Button>();
        temelOlcek = transform.localScale;
        if (btn != null) btn.onClick.AddListener(() => { if (Ses() != null) ses.DugmeTik(); });
    }

    static SesYoneticisi Ses()
    {
        if (ses == null) ses = FindAnyObjectByType<SesYoneticisi>();
        return ses;
    }

    // IkonYaziDuzeni ikonu yeni yerine koyunca çağırır: eski kayma artık ikonun üstünde değil
    public void IkonKonumuDegisti() { sonKayma = Vector2.zero; }

    bool Aktif() { return btn == null || btn.IsInteractable(); }

    public void OnPointerEnter(PointerEventData e)
    {
        if (!Aktif()) return;
        ustunde = true;
        if (Ses() != null) ses.DugmeUzerine();
        ikonHedefAci += donusAcisi;
        ziplamaBasi = Time.unscaledTime;
    }

    public void OnPointerExit(PointerEventData e) { ustunde = false; basili = false; }
    public void OnPointerDown(PointerEventData e) { if (Aktif()) basili = true; }
    public void OnPointerUp(PointerEventData e) { basili = false; }

    void OnDisable()
    {
        // Menü kapanınca "üstünde" hâlinde takılı kalmasın
        ustunde = basili = false;
        olcek = 1f; olcekHizi = 0f;
        transform.localScale = temelOlcek;
    }

    void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        float t = Time.unscaledTime;

        // Yay (spring): hedefe doğru çeker, sönüm azsa hedefi biraz geçip geri gelir → "boing"
        float hedef = basili ? basiliOlcek : (ustunde ? ustundeOlcek : 1f);
        if (nefesAl && !ustunde && !basili) hedef += 0.03f * Mathf.Sin(t * 3.2f);
        olcekHizi += (hedef - olcek) * yayGucu * dt;
        olcekHizi *= Mathf.Exp(-sonum * dt);
        olcek += olcekHizi * dt;
        float basik = basili ? 0.04f : 0f;   // basılıyken biraz yassılaşır
        transform.localScale = new Vector3(temelOlcek.x * (olcek + basik * 0.5f), temelOlcek.y * (olcek - basik), temelOlcek.z);

        if (ikon == null) return;
        Vector2 kayma = Vector2.zero;
        switch (ikonHareketi)
        {
            case IkonHareketi.Don:
                ikonAci = Mathf.Lerp(ikonAci, ikonHedefAci, 1f - Mathf.Exp(-10f * dt));
                ikon.localRotation = Quaternion.Euler(0f, 0f, -ikonAci);
                break;
            case IkonHareketi.Ittir:
                if (ustunde) kayma.x = ittirYonu * Mathf.Abs(Mathf.Sin(t * 7f)) * 7f;
                break;
            case IkonHareketi.Zipla:
                float z = (t - ziplamaBasi) / 0.35f;
                if (z >= 0f && z <= 1f) kayma.y = 4f * z * (1f - z) * 14f;
                break;
        }
        // Kaymayı farkla uygula: ikonun yerini başkası (IkonYaziDuzeni) değiştirse de bozulmasın
        ikon.anchoredPosition += kayma - sonKayma;
        sonKayma = kayma;
    }
}
