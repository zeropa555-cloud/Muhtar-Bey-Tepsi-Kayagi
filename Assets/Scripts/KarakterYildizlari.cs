// ============================================================================
// Muhtar Bey: Tepsi Kayağı · KarakterYildizlari.cs
// Mekanik: Karakter seçim kartında o karakterle kazanılan en çok yıldızı gösterir.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: her karakter için ayrı hedef koyup tekrar
//          oynamayı ödüllendirmek için.
// ============================================================================

using UnityEngine;
using UnityEngine.UI;

// Bizim ek 13: karakter seçim kartında o karakterle kazanılan en çok yıldız (★★☆).
// Kayıt SonucEkrani'nda: PlayerPrefs "Yildiz_0" (Kerem), "Yildiz_1" (Muhtar Bey).
public class KarakterYildizlari : MonoBehaviour
{
    [SerializeField] int karakter;          // 0 = Kerem, 1 = Muhtar Bey
    [SerializeField] Image[] yildizlar;
    [SerializeField] Sprite dolu;
    [SerializeField] Sprite bos;

    void OnEnable()
    {
        int n = PlayerPrefs.GetInt("Yildiz_" + karakter, 0);
        for (int i = 0; i < yildizlar.Length; i++)
            if (yildizlar[i] != null) yildizlar[i].sprite = i < n ? dolu : bos;
    }
}
