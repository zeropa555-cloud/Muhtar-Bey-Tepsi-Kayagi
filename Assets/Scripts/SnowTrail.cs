// ============================================================================
// Muhtar Bey: Tepsi Kayağı · SnowTrail.cs
// Mekanik: Karda kayarken tepsinin arkasından kar saçılır, havaya kalkınca durur.
// Neden:   Ders 47'den: kaymayı görsel olarak hissettirmek için.
// ============================================================================

using UnityEngine;

// Ders 47: Kerem karın üstünde kayarken tepsinin arkasından kar saçılır, havaya kalkınca durur.
// (Hocanın adı SnowTrail = "Kar İzi")
public class SnowTrail : MonoBehaviour
{
    [SerializeField] ParticleSystem snowParticles;   // "Kar İzi" parçacık objesi (Inspector'dan)

    // Bir çarpıştırıcıya değdiği anda BİR KEZ çalışır (değmeye devam ederken tekrar çalışmaz)
    void OnCollisionEnter2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");   // CrashDetector'daki gibi: sadece zemin

        if (collision.gameObject.layer == layerIndex)
        {
            snowParticles.Play();
        }
    }

    // Çarpıştırıcıya değmeyi bıraktığı anda BİR KEZ çalışır (Kerem havaya kalkınca)
    void OnCollisionExit2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            snowParticles.Stop();
        }
    }
}
