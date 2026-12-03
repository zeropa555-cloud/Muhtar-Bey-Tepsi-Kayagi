// ============================================================================
// Muhtar Bey: Tepsi Kayağı · KameraSiniri.cs
// Mekanik: Kamera pistin sol ucunun ötesini göstermez; Cinemachine'den sonra kamerayı sınırlar.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: oyun başında pistin bittiği yerde boşluk
//          görünüyordu, bunu kapatmak için.
// ============================================================================

using UnityEngine;

// Bizim ek 11: kamera pistin sol ucunun ötesini göstermesin (karakter seçiminde ve oyun başında
// pistin bittiği yerden sonra boşluk görünüyordu). Cinemachine kamerayı her karede yerleştirir;
// biz ondan SONRA (yüksek çalışma sırası) kameranın sol kenarını pistin sol kenarına dayarız.
// DefaultExecutionOrder: bu script'in LateUpdate'i Cinemachine Brain'inkinden sonra çalışsın.
[DefaultExecutionOrder(30000)]
[RequireComponent(typeof(Camera))]
public class KameraSiniri : MonoBehaviour
{
    [SerializeField] Renderer pist;          // Seviye Sprite Şekli (kurulum aracı bağlar)
    [SerializeField] float icPay = 0.5f;     // pistin kenarından biraz içeride dursun (dünya birimi)

    Camera kamera;
    float solSinir = float.NegativeInfinity;

    void Start()
    {
        kamera = GetComponent<Camera>();
        if (pist != null) solSinir = pist.bounds.min.x + icPay;
    }

    void LateUpdate()
    {
        if (kamera == null || !kamera.orthographic || float.IsNegativeInfinity(solSinir)) return;
        float yariGenislik = kamera.orthographicSize * kamera.aspect;
        Vector3 p = transform.position;
        if (p.x - yariGenislik < solSinir)
        {
            p.x = solSinir + yariGenislik;
            transform.position = p;
        }
    }
}
