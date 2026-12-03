// ============================================================================
// Muhtar Bey: Tepsi Kayağı · YavaslatanEngel.cs
// Mekanik: Yumuşak engel (kar yığını): içinden geçersin ama hızın düşer.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: kaza kadar sert olmayan, kısa ama hissedilir bir
//          ceza vermek için.
// ============================================================================

using UnityEngine;

// Bizim ek 6: yumuşak engel (kar yığını). İçinden geçersin ama hızın düşer, "puf".
// Tetikleyici (Is Trigger): Kerem'i durdurmaz, sadece yavaşlatır. Pist (Surface Effector) onu
// birkaç saniyede yeniden hızlandırır; ceza kısa ama hissedilir.
public class YavaslatanEngel : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float kalanHiz = 0.45f;   // hızın ne kadarı kalsın

    float sonCarpma = -10f;   // Kerem'in iki çarpıştırıcısı var; aynı geçişi iki kez sayma

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Player")) return;
        if (Time.time - sonCarpma < 0.5f) return;
        sonCarpma = Time.time;

        var rb = collision.attachedRigidbody;
        if (rb != null) rb.linearVelocity *= kalanHiz;

        var ses = FindAnyObjectByType<SesYoneticisi>();
        if (ses != null) ses.Inis(0.6f);   // "güm" (kar)
        var geri = collision.attachedRigidbody != null ? collision.attachedRigidbody.GetComponent<PuanGeriBildirimi>() : null;
        if (geri != null) geri.Goster(Dil.Al("kar_yigini"), Color.white);
    }
}
