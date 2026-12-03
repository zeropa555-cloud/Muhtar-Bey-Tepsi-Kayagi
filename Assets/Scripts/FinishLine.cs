// ============================================================================
// Muhtar Bey: Tepsi Kayağı · FinishLine.cs
// Mekanik: Bitiş çizgisi (iskeledeki flamalı fener): değince kazanma, parçacık ve sonuç.
// Neden:   Ders 40-44'ten (kazanma koşulu); bitiş temaya göre iskele feneri yapıldı.
// ============================================================================

using UnityEngine;
using UnityEngine.SceneManagement;   // Ders 41: sahneleri yönetmek için (SceneManager)

// Ders 40: bitiş çizgisi (bizde kırmızı flamalı sokak feneri). Kazanma koşulu.
public class FinishLine : MonoBehaviour
{
    // Ders 42: "sihirli sayı" yerine Inspector'dan ayarlanan bekleme süresi (saniye)
    [SerializeField] float restartDelay = 1f;
    // Ders 44: başka objedeki parçacık sistemi → GetComponent olmaz, Inspector'dan sürükle-bırak
    [SerializeField] ParticleSystem finishParticles;
    bool hasFinished;   // Bizim ek 4: Kerem'in iki çarpıştırıcısı var; çan bir kez çalsın

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Katmanın sıra numarasını adından al: katmanların sırası değişse de kod bozulmaz
        int layerIndex = LayerMask.NameToLayer("Player");

        // Sadece Player katmanındaki obje (Kerem) değerse kazanır; başka hareketli şeyler sayılmaz
        if (collision.gameObject.layer == layerIndex && !hasFinished)
        {
            hasFinished = true;
            var ses = FindAnyObjectByType<SesYoneticisi>();   // Bizim ek 4: iskele çanı
            if (ses != null) ses.BitisCizgisi();
            OyunHissi.Bitis();   // bizim ek 15: bir anlık ağır çekim
            // Ders 42: hemen değil, restartDelay saniye sonra ReloadScene'i çağır.
            // Invoke metodun adını yazı (string) olarak alır, parantez yok; sadece bu sınıftaki
            // parametresiz metotları çağırabilir (o yüzden LoadScene'i kendi metodumuza koyduk).
            Debug.Log("Kazandın! Kerem iskeleye vardı.");
            finishParticles.Play();   // Ders 44: kırmızı-beyaz konfeti
            // Bizim ek 3: eskiden Invoke("ReloadScene") → sahne baştan. Artık sonuç ekranı açılıyor,
            // sahneyi oradaki "Tekrar Oyna" düğmesi yeniden yüklüyor.
            Invoke("ShowResult", restartDelay);
        }
    }

    // Bizim ek 3 (eskiden ders 42'deki ReloadScene)
    void ShowResult()
    {
        FindAnyObjectByType<SonucEkrani>().Goster(true);
    }
}
