// ============================================================================
// Muhtar Bey: Tepsi Kayağı · InisKarTozu.cs
// Mekanik: Sert inişte tepsinin altından iki yana kar sıçrar.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: (ders 44'ün yöntemiyle) inişi hissettirmek için.
// ============================================================================

using UnityEngine;

// Bizim eklememiz (ders 44'ün yöntemiyle): Kerem yüksekten kara sert inince tepsinin altından
// iki yana kar sıçrar. Sadece sert inişte çalışır; kayarken ve küçük tümseklerde çalışmaz.
public class InisKarTozu : MonoBehaviour
{
    [SerializeField] ParticleSystem inisParticles;   // "İniş Kar Tozu" objesi (Inspector'dan)
    [SerializeField] float minInisHizi = 6f;         // yere dik çarpma hızı bundan büyükse kar sıçrar

    void OnCollisionEnter2D(Collision2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if (collision.gameObject.layer != layerIndex) return;

        // relativeVelocity yana kaymayı da içerir (hep ~15); sadece yere dik bileşen sertliği gösterir
        ContactPoint2D temas = collision.GetContact(0);
        float darbe = Mathf.Abs(Vector2.Dot(collision.relativeVelocity, temas.normal));
        if (darbe < minInisHizi) return;

        // Efekt dünya uzayında: Kerem kayıp giderken kar sıçradığı yerde kalır
        inisParticles.transform.position = temas.point;
        inisParticles.Play();

        // Bizim ek 4: "güm" — ne kadar sert (6..20) o kadar yüksek
        var ses = FindAnyObjectByType<SesYoneticisi>();
        if (ses != null) ses.Inis(Mathf.InverseLerp(minInisHizi, 20f, darbe));
        OyunHissi.Inis(Mathf.InverseLerp(minInisHizi, 20f, darbe));   // bizim ek 15: hafif sekme
    }
}
