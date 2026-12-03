// ============================================================================
// Muhtar Bey: Tepsi Kayağı · PowerUpManager.cs
// Mekanik: Toplanan güçlendirme (salep / simit): alınınca gizlenir, süre bitince etkiyi geri alır.
// Neden:   Ders 53-54'ten; güçlendirmeler İstanbul kışına göre salep ve simit yapıldı.
// ============================================================================

using UnityEngine;

// Ders 53: toplanacak güçlendirme nesnesinin (bizde salep / simit) mantığı.
// Hangi güçlendirme olduğunu Inspector'daki PowerUpSO dosyası söyler; asıl etkiyi PlayerController
// uygular (oyuncunun değişkenlerini oyuncunun kendisi değiştirsin).
// Ders 54: alınınca gizlenir, PowerUpSO'daki süre kadar geri sayar, bitince etkiyi geri alır.
public class PowerUpManager : MonoBehaviour
{
    [SerializeField] PowerUpSO powerUp;   // Short Speed, Long Speed, Short Torque...

    PlayerController player;
    SpriteRenderer spriteRenderer;   // Ders 54: alınınca gizlemek için
    // Ders 54: geri sayım ayrı değişkende. PowerUpSO'daki time'ı azaltsaydık dosyanın kendisi
    // kalıcı olarak değişirdi (ScriptableObject proje dosyası, oyun bitince de değişik kalır).
    float timeLeft;
    SesYoneticisi sesYoneticisi;   // Bizim ek 4

    void Start()
    {
        // Hoca FindFirstObjectByType diyor; Unity 6.5'ten beri eskidi, FindAnyObjectByType kullanıyoruz.
        player = FindAnyObjectByType<PlayerController>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        timeLeft = powerUp.GetTime();   // örn. Short Torque → 5 sn (kursta 2 sn; çok kısa kaldı, hissedilmiyordu)
        sesYoneticisi = FindAnyObjectByType<SesYoneticisi>();   // Bizim ek 4
    }

    void Update()
    {
        CountdownTimer();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // FinishLine'dan kopya: dokunan gerçekten oyuncu mu?
        int layerIndex = LayerMask.NameToLayer("Player");

        // Ders 54: Kerem'in iki çarpıştırıcısı var (tepsi kapsülü + kafa dairesi); ikisi de değerse
        // güçlendirme iki kez çalışırdı. Görünüyorsa = henüz alınmadı. (bool, "== true" gereksiz)
        if (collision.gameObject.layer == layerIndex && spriteRenderer.enabled)
        {
            spriteRenderer.enabled = false;   // Ders 54: alınınca kaybolsun (Destroy değil: sayaç çalışsın)
            // Tek tek değer yerine bütün veri kabını (ScriptableObject) veriyoruz
            player.ActivatePowerUp(powerUp);
            if (sesYoneticisi != null) sesYoneticisi.Guclendirme();   // Bizim ek 4
        }
    }

    void CountdownTimer()
    {
        // Sadece alındıysa (gizlendiyse) say
        if (!spriteRenderer.enabled)
        {
            // Sıfırın üstündeyken say; altına inince durur (sonsuza kadar eksiye gitmesin)
            if (timeLeft > 0)
            {
                // Time.deltaTime = son karenin kaç saniye sürdüğü; her kare çıkarınca saniye saniye azalır
                timeLeft -= Time.deltaTime;

                // Bu if sadece bir kez doğru olur: sayaç tam bittiği karede
                if (timeLeft <= 0)
                {
                    player.DeactivatePowerUp(powerUp);
                }
            }
        }
    }
}
