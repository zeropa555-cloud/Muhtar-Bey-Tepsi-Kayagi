// ============================================================================
// Muhtar Bey: Tepsi Kayağı · PuanBalonu.cs
// Mekanik: Tek bir uçan puan yazısı: karakterin üstünde yükselir, solar, silinir.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: puanın nereden geldiğini anında göstermek için
//          (PuanGeriBildirimi oluşturur).
// ============================================================================

using UnityEngine;
using TMPro;

// Bizim ek 5 (PuanGeriBildirimi oluşturur).
// Tek bir uçan yazı: hedefin (Kerem) üstünde kalır ama onunla dönmez, yükselir, solar, silinir.
public class PuanBalonu : MonoBehaviour
{
    Transform hedef;
    float yukseklik;
    float omur;
    float gecen;
    TextMeshPro yazi;
    Color ilkRenk;

    public void Baslat(Transform takipEdilecek, float baslangic, float sure)
    {
        hedef = takipEdilecek;
        yukseklik = baslangic;
        omur = sure;
        yazi = GetComponent<TextMeshPro>();
        ilkRenk = yazi.color;
        Konumla();
    }

    void Update()
    {
        gecen += Time.deltaTime;
        yukseklik += 1.5f * Time.deltaTime;                      // yukarı süzül
        float oran = gecen / omur;
        float alfa = oran < 0.6f ? 1f : 1f - (oran - 0.6f) / 0.4f;   // son %40'ta sol
        yazi.color = new Color(ilkRenk.r, ilkRenk.g, ilkRenk.b, Mathf.Clamp01(alfa));
        float olcek = oran < 0.15f ? Mathf.Lerp(0.6f, 1.1f, oran / 0.15f) : 1f;   // "pat" diye büyüyerek çık
        transform.localScale = Vector3.one * olcek;
        Konumla();
        if (gecen >= omur) Destroy(gameObject);
    }

    void Konumla()
    {
        if (hedef != null) transform.position = hedef.position + Vector3.up * yukseklik;
    }
}
