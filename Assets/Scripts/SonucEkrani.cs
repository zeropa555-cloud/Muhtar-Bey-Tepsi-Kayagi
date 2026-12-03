// ============================================================================
// Muhtar Bey: Tepsi Kayağı · SonucEkrani.cs
// Mekanik: Bitiş / kaza sonuç kartı: puan, bitirme bonusu, en iyi puan ve yıldızlar.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: kurs sürümünde sahne direkt baştan başlıyordu,
//          oyuncu puanını göremiyordu.
// ============================================================================

using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Bizim ek 3: bitiş ekranı + en iyi skor.
// Kurs sürümünde bitişte ya da kazada sahne direkt baştan başlıyordu; oyuncu puanını göremiyordu.
// Şimdi: 1 sn sonra (FinishLine/CrashDetector'ın restartDelay'i) sonuç kartı açılır, oyun durur.
// Bitirene +500 bonus (hocanın ders 50'deki fikri), en iyi puan PlayerPrefs'te saklanır.
// "Result Canvas" hep açık durur (FindAnyObjectByType bulsun diye), içindeki "Panel" kapalı başlar.
public class SonucEkrani : MonoBehaviour
{
    [SerializeField] GameObject panel;            // kartın tamamı (başta kapalı)
    [SerializeField] TMP_Text baslikYazisi;       // İskeleye vardın! / Kara gömüldün!
    [SerializeField] TMP_Text puanYazisi;
    [SerializeField] TMP_Text enIyiYazisi;
    [SerializeField] GameObject rekorYazisi;      // "Yeni rekor!" (sadece rekor kırılınca)
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] int bitisBonusu = 500;

    // Bizim ek 13: yıldızlar. Bitiren en az 1 yıldız alır; kazada en fazla 1 (puan yeterse).
    [SerializeField] YildizGostergesi yildizlar;
    [SerializeField] int ikiYildizPuani = 5000;
    [SerializeField] int ucYildizPuani = 8000;
    [SerializeField] int kazaYildizPuani = 2500;

    const string EnIyiAnahtari = "EnIyiPuan";     // PlayerPrefs: bilgisayarda kalıcı küçük kayıt
    bool gosterildi;                              // kazadan sonra bir de bitiş (ya da tersi) gelmesin

    void Start()
    {
        panel.SetActive(false);
    }

    // FinishLine (kazandi = true) ve CrashDetector (false) çağırır
    public void Goster(bool kazandi)
    {
        if (gosterildi) return;
        gosterildi = true;

        if (kazandi) scoreManager.AddScore(bitisBonusu);
        int puan = scoreManager.GetScore();

        int enIyi = PlayerPrefs.GetInt(EnIyiAnahtari, 0);
        bool rekor = puan > enIyi;
        if (rekor)
        {
            enIyi = puan;
            PlayerPrefs.SetInt(EnIyiAnahtari, enIyi);
            PlayerPrefs.Save();
        }

        // Ek 10: yazılar seçili dilde (Dil.Al)
        baslikYazisi.text = Dil.Al(kazandi ? "kazandin" : "kaybettin");
        puanYazisi.text = kazandi ? Dil.Al("puan_bitis", puan, bitisBonusu) : Dil.Al("puan", puan);
        enIyiYazisi.text = Dil.Al("en_iyi", enIyi);
        rekorYazisi.SetActive(rekor && puan > 0);

        // Bizim ek 13: yıldız hesabı + karakter başına kayıt (en iyi puan ve en çok yıldız)
        int yildiz = kazandi
            ? 1 + (puan >= ikiYildizPuani ? 1 : 0) + (puan >= ucYildizPuani ? 1 : 0)
            : (puan >= kazaYildizPuani ? 1 : 0);
        int k = CharSelectManager.SonSecim;
        if (k >= 0)
        {
            if (puan > PlayerPrefs.GetInt("EnIyiPuan_" + k, 0)) PlayerPrefs.SetInt("EnIyiPuan_" + k, puan);
            if (yildiz > PlayerPrefs.GetInt("Yildiz_" + k, 0)) PlayerPrefs.SetInt("Yildiz_" + k, yildiz);
            PlayerPrefs.Save();
        }

        var cubuk = FindAnyObjectByType<IlerlemeCubugu>();   // ek 14: en uzak mesafeyi kaydet
        if (cubuk != null) cubuk.Kaydet();

        Time.timeScale = 0;   // arkada oyun dursun (ders 58)
        var ses = FindAnyObjectByType<SesYoneticisi>();   // Bizim ek 4: saksafon (ses timeScale'den etkilenmez)
        if (ses != null) ses.Sonuc(kazandi);
        MuzikYoneticisi.Sonuc();   // ek 12: müzik sussun, saksafon duyulsun
        panel.SetActive(true);
        if (yildizlar != null) yildizlar.Goster(yildiz);   // panel açıkken başlasın (coroutine)
    }

    // Düğme: aynı karakterle baştan (seçim menüsü atlanır)
    public void TekrarOyna()
    {
        CharSelectManager.otomatikSec = true;
        SceneManager.LoadScene(0);
    }

    // Düğme: seçim menüsüne dön
    public void KarakterDegistir()
    {
        CharSelectManager.otomatikSec = false;
        AnaMenu.dogrudanSecim = true;   // bizim ek 7: ana menüyü atla, direkt karakter seçimi
        SceneManager.LoadScene(0);
    }
}
