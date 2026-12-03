// ============================================================================
// Muhtar Bey: Tepsi Kayağı · OyunHissi.cs
// Mekanik: Oyun hissi: kazada ekran sarsıntısı, bitişte ağır çekim, hızlanınca kamera uzaklaşması.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: vuruşları ve hızı daha güçlü hissettirmek
//          (juice) için.
// ============================================================================

using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

// Bizim ek 15: oyun hissi ("juice"). Takip Kamerası'nda durur.
// 1) Kazada ekran sarsılır, sert inişte hafifçe sekiyor: Cinemachine Impulse (darbe kaynağı burada,
//    dinleyici Takip Kamerası'ndaki CinemachineImpulseListener; kamerayı Cinemachine'in kendisi sarsar).
// 2) İskeleye varınca bir anlık ağır çekim (Time.timeScale düşer, gerçek zamanla geri gelir).
//    fixedDeltaTime da aynı oranda küçülür ki fizik ağır çekimde takılmasın.
// 3) Hızlandıkça kamera biraz uzaklaşır (ortografik boy büyür), yavaşlayınca geri gelir.
[RequireComponent(typeof(CinemachineImpulseSource))]
public class OyunHissi : MonoBehaviour
{
    static OyunHissi ornek;

    [Header("Sarsıntı")]
    [SerializeField] float kazaSarsintisi = 0.6f;
    [SerializeField] float inisSarsintisi = 0.25f;

    [Header("Ağır çekim (bitiş)")]
    [SerializeField, Range(0.05f, 1f)] float agirCekimOlcegi = 0.3f;
    [SerializeField] float agirCekimSuresi = 0.9f;   // gerçek saniye

    [Header("Hızlanınca uzaklaşma")]
    [SerializeField] float hizBaslangic = 16f;     // bu hızdan sonra uzaklaşmaya başlar
    [SerializeField] float hizTam = 24f;           // bu hızda en uzak
    [SerializeField] float uzaklasma = 1.6f;       // ortografik boya eklenen en fazla değer

    CinemachineCamera cm;
    CinemachineImpulseSource darbe;
    Rigidbody2D oyuncu;
    float temelBoy, boy;

    void Awake()
    {
        ornek = this;
        cm = GetComponent<CinemachineCamera>();
        darbe = GetComponent<CinemachineImpulseSource>();
        if (cm != null) temelBoy = boy = cm.Lens.OrthographicSize;
    }

    void Start()
    {
        var pc = FindAnyObjectByType<PlayerController>();
        if (pc != null) oyuncu = pc.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (cm == null || oyuncu == null) return;
        float hiz = oyuncu.linearVelocity.magnitude;
        float hedef = temelBoy + uzaklasma * Mathf.InverseLerp(hizBaslangic, hizTam, hiz);
        boy = Mathf.Lerp(boy, hedef, 1f - Mathf.Exp(-1.5f * Time.deltaTime));   // yumuşak geçiş
        var lens = cm.Lens;
        lens.OrthographicSize = boy;
        cm.Lens = lens;
    }

    // --- Diğer scriptler çağırır ---
    public static void Kaza() { if (ornek != null) ornek.Sars(ornek.kazaSarsintisi, true); }
    public static void Inis(float siddet) { if (ornek != null && siddet > 0.3f) ornek.Sars(ornek.inisSarsintisi * siddet, false); }
    public static void Bitis() { if (ornek != null) ornek.StartCoroutine(ornek.AgirCekim()); }

    void Sars(float guc, bool kaza)
    {
        if (darbe == null) return;
        var tanim = darbe.ImpulseDefinition;
        tanim.ImpulseShape = kaza ? CinemachineImpulseDefinition.ImpulseShapes.Rumble : CinemachineImpulseDefinition.ImpulseShapes.Bump;
        tanim.ImpulseDuration = kaza ? 0.35f : 0.15f;
        darbe.GenerateImpulseWithVelocity(new Vector3(guc * 0.6f, -guc, 0f));
    }

    IEnumerator AgirCekim()
    {
        float eskiSabit = Time.fixedDeltaTime;
        Time.timeScale = agirCekimOlcegi;
        Time.fixedDeltaTime = eskiSabit * agirCekimOlcegi;
        yield return new WaitForSecondsRealtime(agirCekimSuresi);
        // Bu arada sonuç ekranı ya da duraklatma oyunu durdurduysa ona dokunma
        if (Mathf.Approximately(Time.timeScale, agirCekimOlcegi)) Time.timeScale = 1f;
        Time.fixedDeltaTime = eskiSabit;
    }
}
