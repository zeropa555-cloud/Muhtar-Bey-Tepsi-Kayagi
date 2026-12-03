// ============================================================================
// Muhtar Bey: Tepsi Kayağı · CrashDetector.cs
// Mekanik: Kafa zemine değerse kaza: ses, parçacık ve sonuç ekranı bir kez çalışır.
// Neden:   Ders 40'tan (kaybetme koşulu); tek iş yapan ayrı script, çoklu tetiklenme hatası bizim
//          ekimizle düzeltildi.
// ============================================================================

using UnityEngine;
using UnityEngine.SceneManagement;   // Ders 41

// Ders 40: Kerem'in kafasındaki tetikleyici daire zemine değerse kaybeder. Kaybetme koşulu.
// PlayerController'a eklemek yerine ayrı script: her script tek bir iş yapsın.
public class CrashDetector : MonoBehaviour
{
    [SerializeField] float restartDelay = 1f;   // Ders 42
    [SerializeField] ParticleSystem crashParticles;   // Ders 44
    PlayerController playerController;   // Ders 48
    // Bizim ek 4: kafa yere birden çok kez değebiliyor; ses, parçacık ve sonuç ekranı bir kez olsun
    bool hasCrashed;

    // Ders 48: sahnede tek Player var, oyun başlarken onun PlayerController'ını bul.
    // Hoca FindFirstObjectByType diyor; Unity 6.5'ten beri eskidi, FindAnyObjectByType kullanıyoruz.
    void Start()
    {
        playerController = FindAnyObjectByType<PlayerController>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");

        if (collision.gameObject.layer == layerIndex)
        {
            Kaza();
        }
    }

    // Bizim ek 6: kaza kodu ayrı metotta; engeller (Engel.cs) de çağırabilsin diye public
    public void Kaza()
    {
        if (hasCrashed) return;
        hasCrashed = true;
        var ses = FindAnyObjectByType<SesYoneticisi>();   // Bizim ek 4: tepsi tangırtısı
        if (ses != null) ses.Kaza();
        OyunHissi.Kaza();   // bizim ek 15: ekran sarsıntısı
        // Ders 42: kafa üstü düşünce oyuncu ne olduğunu görsün, restartDelay saniye sonra baştan
        Debug.Log("Kaybettin! Kerem kafa üstü kara gömüldü.");
        playerController.DisableControls();   // Ders 48: kazadan sonra Kerem döndürülemez
        crashParticles.Play();   // Ders 44: kar tozu + baklava kırıntısı
        Invoke("ShowResult", restartDelay);   // bizim ek 3: eskiden ReloadScene
    }

    // Bizim ek 3 (eskiden ders 42'deki ReloadScene): sonuç ekranı, "Kara gömüldün!"
    void ShowResult()
    {
        FindAnyObjectByType<SonucEkrani>().Goster(false);
    }
}
