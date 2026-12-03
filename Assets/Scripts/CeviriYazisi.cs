using UnityEngine;
using TMPro;

// Bizim ek 10: sabit bir arayüz yazısını seçili dile çevirir (Oyna/Play gibi).
// Dil değişince Dil.Degisti olayı gelir, yazı kendini yeniler. Kurulum aracı anahtarı bağlar.
[RequireComponent(typeof(TMP_Text))]
public class CeviriYazisi : MonoBehaviour
{
    [SerializeField] string anahtar;

    TMP_Text yazi;

    void OnEnable()
    {
        Dil.Degisti += Yenile;
        Yenile();
    }

    void OnDisable()
    {
        Dil.Degisti -= Yenile;
    }

    void Yenile()
    {
        if (yazi == null) yazi = GetComponent<TMP_Text>();
        if (!string.IsNullOrEmpty(anahtar)) yazi.text = Dil.Al(anahtar);
    }
}
