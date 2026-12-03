// ============================================================================
// Muhtar Bey: Tepsi Kayağı · SesIkonu.cs
// Mekanik: Ayarlardaki ses kaydırıcısının ikonu: sıfırda sessiz ikonuna döner, ses açıldıkça büyür.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: ayarların görsel geri bildirim vermesi için.
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

// Bizim ek 9: ayarlardaki ses kaydırıcısının yanındaki ikon. Ses sıfıra inince "sessiz" ikonuna
// döner (kapalı resmi yoksa soluklaşır), ses açıldıkça ikon hafifçe büyür.
public class SesIkonu : MonoBehaviour
{
    [SerializeField] Slider kaydirici;
    [SerializeField] Sprite acik;
    [SerializeField] Sprite kapali;     // boşsa ikon soluklaşır

    Image img;
    Vector3 temel;

    void Awake()
    {
        img = GetComponent<Image>();
        temel = transform.localScale;
    }

    void Update()
    {
        if (kaydirici == null || img == null) return;
        float v = kaydirici.value;
        bool kisik = v <= 0.001f;
        if (kapali != null) img.sprite = kisik ? kapali : acik;
        else img.color = new Color(1f, 1f, 1f, kisik ? 0.4f : 1f);
        transform.localScale = temel * (0.9f + 0.15f * v);
    }
}
