// ============================================================================
// Muhtar Bey: Tepsi Kayağı · Engel.cs
// Mekanik: Sert engel (çöp konteyneri, bank): üstüne düşersen kayarsın, yandan çarparsan kaza;
//          zıplayarak aşılır.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: yokuşa beceri isteyen engeller koymak ve
//          zıplamaya bir anlam vermek için.
// ============================================================================

using UnityEngine;

// Bizim ek 6: sert engel (çöp konteyneri, bank). Üstüne düşersen üstünden kayıp geçersin,
// yanından çarparsan kaza. Zıplayarak (Space) aşılır.
// Engel Default katmanda (Floor değil): kafa tetikleyicisi engeli zemin sanıp kaza saymasın,
// karar burada verilsin.
public class Engel : MonoBehaviour
{
    [Tooltip("Çarpma yönü engelin 'yukarı'sına bu kadar yakınsa (0..1) üstüne iniş sayılır, değilse kaza.")]
    [SerializeField, Range(0f, 1f)] float ustEsigi = 0.6f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;

        // Temas normali ile engelin yukarı yönü aynı doğrultudaysa üstten geldi; yatıksa yandan çarptı
        Vector2 n = collision.GetContact(0).normal;
        float ustten = Mathf.Abs(Vector2.Dot(n, transform.up));
        if (ustten >= ustEsigi) return;

        var kaza = collision.gameObject.GetComponent<CrashDetector>();
        if (kaza != null) kaza.Kaza();
    }
}
