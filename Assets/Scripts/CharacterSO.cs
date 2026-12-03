// ============================================================================
// Muhtar Bey: Tepsi Kayağı · CharacterSO.cs
// Mekanik: Karakterlerin oynanış değerleri (ScriptableObject): Kerem çevik, Muhtar Bey ağır ama
//          hızlı.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: karakter seçimi sadece görünüş değil, gerçek bir
//          karar olsun diye.
// ============================================================================

using UnityEngine;

// Bizim ek 2: karakterlerin oynanış değerleri (ders 52'deki PowerUpSO gibi bir veri kabı).
// Her karakterin bir artısı bir eksisi var ki seçim gerçek bir karar olsun:
//   Kerem      → çevik: hızlı döner, çok takla atar, takla başına normal puan.
//   Muhtar Bey → ağır abi: daha hızlı kayar, havada daha sabit, ama yavaş döner; takla zor → daha çok puan.
// Yeni karakter = Project'te sağ tık → Create → Character, değerleri doldur, koda dokunma.
[CreateAssetMenu(fileName = "Character", menuName = "Character")]
public class CharacterSO : ScriptableObject
{
    [SerializeField] float torqueAmount = 10f;     // dönme gücü (büyük = hızlı döner)
    [SerializeField] float angularDamping = 15f;   // dönmeye direnç (büyük = havada sabit, yavaş döner)
    [SerializeField] float baseSpeed = 15f;        // pistin normal itişi
    [SerializeField] float boostSpeed = 20f;       // yukarı ok basılıyken
    [SerializeField] float gravityScale = 0.9f;    // ağırlık (büyük = çabuk düşer, havada az kalır)
    [SerializeField] int flipScore = 100;          // takla başına puan

    // Getter'lar (ders 53): alanlar private kalır, sadece okunur
    public float GetTorqueAmount() { return torqueAmount; }
    public float GetAngularDamping() { return angularDamping; }
    public float GetBaseSpeed() { return baseSpeed; }
    public float GetBoostSpeed() { return boostSpeed; }
    public float GetGravityScale() { return gravityScale; }
    public int GetFlipScore() { return flipScore; }
}
