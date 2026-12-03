// ============================================================================
// Muhtar Bey: Tepsi Kayağı · PanelAcilis.cs
// Mekanik: Panel (Ayarlar, Duraklat, Sonuç) açılınca küçükten büyüyerek gelir.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: arayüz geçişlerini yumuşatmak için.
// ============================================================================

using UnityEngine;

// Bizim ek 8: panel (Ayarlar, Duraklat, Sonuç kartı) açılınca küçükten "pat" diye büyüyerek gelir.
public class PanelAcilis : MonoBehaviour
{
    [SerializeField] float baslangicOlcegi = 0.8f;
    float olcek, hiz;
    Vector3 temel;
    bool hazir;

    void Awake() { temel = transform.localScale; hazir = true; }

    void OnEnable()
    {
        if (!hazir) Awake();
        olcek = baslangicOlcegi; hiz = 0f;
        transform.localScale = temel * olcek;
    }

    void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        hiz += (1f - olcek) * 260f * dt;
        hiz *= Mathf.Exp(-14f * dt);
        olcek += hiz * dt;
        transform.localScale = temel * olcek;
    }
}
