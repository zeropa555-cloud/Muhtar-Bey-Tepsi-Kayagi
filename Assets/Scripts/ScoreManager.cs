// ============================================================================
// Muhtar Bey: Tepsi Kayağı · ScoreManager.cs
// Mekanik: Puanı tutar ve ekrandaki yazıyı günceller.
// Neden:   Ders 50'den; tek iş yapan ayrı script, dil değişince yazı da yenileniyor.
// ============================================================================

using UnityEngine;
using TMPro;   // Ders 50: TextMeshPro tiplerini (TMP_Text) kullanmak için

// Ders 50: puanı tutar ve ekrandaki yazıyı günceller. Canvas'ın üstünde durur.
// PlayerController'a koymak yerine ayrı script: her script tek bir iş yapsın.
public class ScoreManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;   // Canvas → Score Text (kurulum aracı bağlar)

    int score = 0;

    // Bizim ek 10: dil değişince "Puan"/"Score" yazısı yenilensin
    void OnEnable() { Dil.Degisti += Yaz; Yaz(); }
    void OnDisable() { Dil.Degisti -= Yaz; }
    void Yaz() { if (scoreText != null) scoreText.text = Dil.Al("puan", score); }

    // Ders 50: fonksiyon parametresi. Çağıran ne kadar puan ekleneceğini parantez içinde söyler:
    // takla → AddScore(100), ileride bitiş → AddScore(500) gibi. Tek metot, farklı miktarlar.
    // public → PlayerController çağırabilsin (ders 48).
    public void AddScore(int additionalScore)
    {
        score += additionalScore;
        Yaz();
    }

    // Bizim ek 3: sonuç ekranı puanı okuyabilsin (getter, ders 53)
    public int GetScore()
    {
        return score;
    }
}
