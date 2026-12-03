// ============================================================================
// Muhtar Bey: Tepsi Kayağı · DuraklatMenusu.cs
// Mekanik: Esc ile duraklatma: Devam / Yeniden başla / Ana menü / Ayarlar.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: oyuncu oyunu durdurabilsin diye; kurs sürümünde
//          yoktu.
// ============================================================================

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Bizim ek 7: oyun sırasında Esc → duraklat (Devam / Yeniden başla / Ana menü). Esc tekrar = devam.
// Sadece oyun akarken açılır (menüde, karakter seçiminde, sonuç ekranında timeScale zaten 0).
public class DuraklatMenusu : MonoBehaviour
{
    [SerializeField] GameObject panel;   // başta kapalı
    [SerializeField] GameObject duraklatDugmesi;   // ek 8: sağ üstte ‖ düğmesi (fareyle/dokunarak)

    bool duraklatildi;

    void Start()
    {
        panel.SetActive(false);
    }

    void Update()
    {
        // Düğme sadece oyun akarken görünsün (menüde, seçimde, sonuçta, duraklatınca gizli)
        if (duraklatDugmesi != null)
        {
            bool goster = !duraklatildi && Time.timeScale > 0f;
            if (duraklatDugmesi.activeSelf != goster) duraklatDugmesi.SetActive(goster);
        }

        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (AyarlarMenusu.Acik) { AyarlarMenusu.Ornek.Kapat(); return; }   // ek 10: önce ayarları kapat
        if (duraklatildi) Devam();
        else if (Time.timeScale > 0f) Duraklat();
    }

    public void Duraklat()
    {
        duraklatildi = true;
        Time.timeScale = 0;
        panel.SetActive(true);
        MuzikYoneticisi.Kis(true);   // ek 12
    }

    public void Devam()
    {
        duraklatildi = false;
        Time.timeScale = 1;
        panel.SetActive(false);
        MuzikYoneticisi.Kis(false);
    }

    // Ek 10: duraklatma ekranından ayarlar (ses, dil)
    public void Ayarlar()
    {
        if (AyarlarMenusu.Ornek != null) AyarlarMenusu.Ornek.Ac();
    }

    public void YenidenBasla()
    {
        CharSelectManager.otomatikSec = true;   // aynı karakterle, menüsüz
        SceneManager.LoadScene(0);
    }

    public void AnaMenuyeDon()
    {
        CharSelectManager.otomatikSec = false;
        AnaMenu.dogrudanSecim = false;
        SceneManager.LoadScene(0);
    }
}
