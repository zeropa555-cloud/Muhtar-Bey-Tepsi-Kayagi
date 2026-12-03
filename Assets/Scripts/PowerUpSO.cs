// ============================================================================
// Muhtar Bey: Tepsi Kayağı · PowerUpSO.cs
// Mekanik: Güçlendirme verisi (ScriptableObject): tür, değer ve süre.
// Neden:   Ders 52'den: veriyi mantıktan ayırmak; yeni güçlendirme = yeni dosya, kod değişmez.
// ============================================================================

using UnityEngine;

// Ders 52: ScriptableObject = Inspector'da düzenlenen, proje klasöründe dosya olarak duran bir VERİ KABI.
// MonoBehaviour değil: sahnedeki bir objeye eklenmez. Veri (bu dosya) ile mantık (PowerUpManager +
// PlayerController) ayrı durur; yeni güçlendirme = yeni dosya, kod değişmez.
// CreateAssetMenu: Project'te sağ tık → Create → PowerUp menüsünü ve varsayılan dosya adını ekler.
[CreateAssetMenu(fileName = "PowerUp", menuName = "PowerUp")]
public class PowerUpSO : ScriptableObject
{
    [SerializeField] string powerUpType;   // "speed" (hız) ya da "torque" (dönme gücü)
    [SerializeField] float valueChange;    // ne kadar artıracak
    [SerializeField] float time;           // kaç saniye sürecek

    // Ders 53: getter metotları. Alanlar private kalır (başka script yanlışlıkla değiştiremez),
    // ama değerleri okunabilir. void yerine dönüş tipi yazılır, sonunda "return" şart.
    // Buna kapsülleme (encapsulation) denir.
    public string GetPowerUpType()
    {
        return powerUpType;
    }

    public float GetValueChange()
    {
        return valueChange;
    }

    public float GetTime()
    {
        return time;
    }
}
