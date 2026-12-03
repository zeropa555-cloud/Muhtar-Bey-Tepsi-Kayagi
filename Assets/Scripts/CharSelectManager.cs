// ============================================================================
// Muhtar Bey: Tepsi Kayağı · CharSelectManager.cs
// Mekanik: Karakter seçim menüsü: seçilen karakterin görselini ve oynanış değerlerini oyuncuya
//          verir.
// Neden:   Ders 58'den; bizim ekimizle seçilen karakterin değerleri (CharacterSO) oyuna
//          uygulanıyor.
// ============================================================================

using UnityEngine;

// Ders 58: karakter seçim menüsü (Select Canvas üzerinde). "Car" araba değil, "Character" kısaltması.
// Akış: oyun açılınca durur → oyuncu bir düğmeye basar → o karakterin görseli açılır →
// oyun devam eder, seçim menüsü kapanır, puan yazısı açılır.
// Bizim ek 2: seçilen karakterin oynanış değerleri (CharacterSO) PlayerController'a verilir.
public class CharSelectManager : MonoBehaviour
{
    [SerializeField] GameObject scoreCanvas;    // sadece aç/kapa yapacağımız için bileşen değil GameObject
    [SerializeField] GameObject keremSprite;    // hocada dinoSprite
    [SerializeField] GameObject muhtarSprite;   // hocada frogSprite
    [SerializeField] CharacterSO keremData;     // bizim ek 2: çevik
    [SerializeField] CharacterSO muhtarData;    // bizim ek 2: ağır abi

    PlayerController player;   // bizim ek 2

    // Bizim ek 3: sonuç ekranındaki "Tekrar Oyna" için. static = sahne yeniden yüklenince de kaybolmaz
    // (normal değişkenler obje ile birlikte silinir, static olanlar sınıfa aittir).
    public static bool otomatikSec;
    static int sonSecim = -1;   // 0 = Kerem, 1 = Muhtar Bey
    public static int SonSecim => sonSecim;   // bizim ek 13: sonuç ekranı karakter kaydı için okur

    void Start()
    {
        // Time.timeScale = oyunun hızı. 1 = normal, 1.5 = %150, 0 = her şey durur (fizik, Kerem kaymaz)
        Time.timeScale = 0;
        player = FindAnyObjectByType<PlayerController>();

        // Bizim ek 3: "Tekrar Oyna" ile gelindiyse menüyü atla, son karakterle başla
        if (otomatikSec && sonSecim == 0) ChooseKerem();
        else if (otomatikSec && sonSecim == 1) ChooseMuhtar();
        otomatikSec = false;
        if (gameObject.activeSelf) MuzikYoneticisi.Menu();   // ek 12: seçim ekranında menü müziği
    }

    // public → düğmenin OnClick listesinde seçilebilsin (Inspector → Button → On Click → +)
    public void ChooseKerem()
    {
        keremSprite.SetActive(true);
        player.SetCharacter(keremData);    // bizim ek 2
        sonSecim = 0;                      // bizim ek 3
        BeginGame();
    }

    public void ChooseMuhtar()
    {
        muhtarSprite.SetActive(true);
        player.SetCharacter(muhtarData);   // bizim ek 2
        sonSecim = 1;                      // bizim ek 3
        BeginGame();
    }

    void BeginGame()
    {
        Time.timeScale = 1;              // oyun devam
        MuzikYoneticisi.Oyun();          // ek 12: kayarken tempolu müzik
        scoreCanvas.SetActive(true);     // puan görünsün
        gameObject.SetActive(false);     // gameObject (küçük g) = bu script'in durduğu obje: Select Canvas
    }
}
