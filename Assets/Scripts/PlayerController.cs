// ============================================================================
// Muhtar Bey: Tepsi Kayağı · PlayerController.cs
// Mekanik: Tepsiyi döndürme, hızlanma, zıplama; takla sayma, temiz iniş bonusu ve güçlendirme
//          etkileri.
// Neden:   Ders 39-55'ten (oyuncunun ana kontrolü); zıplama, temiz iniş ve karakter değerleri bizim
//          eklerimiz.
// ============================================================================

using UnityEngine;
using UnityEngine.InputSystem;   // Ders 38: modern Input System'i bu script'e dahil eder

public class PlayerController : MonoBehaviour
{
    // Ders 39: dönme kuvveti. Kodda 1, Inspector'da hocanın değeri 10 (kurulum aracı ayarlar).
    [SerializeField] float torqueAmount = 1f;
    // Ders 46: pistin (Surface Effector) normal hızı ve yukarı oka basınca hızı
    [SerializeField] float baseSpeed = 15f;
    [SerializeField] float boostSpeed = 20f;
    // Ders 55: güçlendirme aktifken Kerem'in arkasından çıkan sıcak kıvılcımlar (kurulum aracı bağlar)
    [SerializeField] ParticleSystem powerUpParticles;
    // Bizim ek 5: takla attıktan sonra tepsinin üstüne düz inersen bonus
    [SerializeField] int temizInisBonusu = 50;
    // Bizim ek 6: zıplama (Space / gamepad A). Sadece yerdeyken. 7.5 → ~3 birim yükseklik,
    // ~1.7 sn havada: 1.7 birimlik çöp konteynerini aşmaya yeter.
    [SerializeField] float jumpForce = 7.5f;
    [SerializeField] float temizInisAcisi = 35f;   // tepsi ile zemin arasındaki açı bundan küçükse "temiz"

    // Ders 38: sınıfın en üstünde (kapsamı tüm sınıf) → Start de Update de görebilir
    InputAction moveAction;
    InputAction jumpAction;   // Bizim ek 6: proje çapındaki Input Actions'ta hazır "Jump" eylemi (Space)
    Rigidbody2D myRigidbody2D;   // Ders 39
    SurfaceEffector2D surfaceEffector2D;   // Ders 46
    Vector2 moveVector;   // Ders 46: iki metot da kullansın diye en üste taşındı
    // Ders 48: Kerem'i kontrol edebiliyor muyuz? Kaza olunca false olur.
    // private (varsayılan) kalıyor; dışarıdan sadece DisableControls() ile değişir.
    bool canControlPlayer = true;
    // Ders 49: takla sayma
    float previousRotation;   // bir önceki karedeki z açısı
    float totalRotation;      // son sayılan takladan beri toplam dönüş (eksi = önden, artı = arkadan)
    // Ders 50: flipCount kaldırıldı; artık puanı ScoreManager tutuyor
    // Ders 58: Score Canvas oyun başında kapalı; FindAnyObjectByType kapalı objeyi bulamaz (null hatası).
    // Bu yüzden Inspector'dan bağlanan SerializeField oldu (kurulum aracı bağlar).
    [SerializeField] ScoreManager scoreManager;
    // Ders 55: aynı anda birden çok güçlendirme aktif olabilir (salep + simit, ya da iki salep).
    // Biri bitince parçacık durmasın; sadece hiç aktif kalmayınca dursun → sayıyoruz.
    int activePowerUpCount;
    // Bizim ek 2: takla başına puan karaktere göre değişir (Kerem 100, Muhtar Bey 150)
    int flipScore = 100;
    SesYoneticisi sesYoneticisi;   // Bizim ek 4
    // Bizim ek 5: kombo ve temiz iniş için havada mıyız, bu atlayışta kaç takla attık
    PuanGeriBildirimi puanGeriBildirimi;
    int zeminTemasi;       // değdiğimiz zemin parçası sayısı (0 = havada)
    int taklaKombo;        // bu atlayıştaki takla sayısı (yere inince sıfır)

    void Start()
    {
        // Proje çapındaki Input Actions dosyasından (Assets/Settings/InputSystem_Actions) "Move" eylemi
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");   // Bizim ek 6
        // Ders 39: Player'daki Rigidbody 2D'yi bir kez alıp sakla
        myRigidbody2D = GetComponent<Rigidbody2D>();
        // Ders 46: sahnedeki Surface Effector 2D'yi bul (pistte; sahnede tek tane olduğu için güvenli).
        // Hoca FindFirstObjectOfType'ı anlatıyor; Unity 6.5'ten beri eskidi (uyarı verir),
        // yerine FindAnyObjectByType kullanılıyor (hoca da videoda bunu söylüyor).
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();
        // Ders 49 (bizim ek): başlangıç açısını al; yoksa ilk karede 0'dan farkı yanlışlıkla dönüş sayılır
        previousRotation = transform.rotation.eulerAngles.z;
        sesYoneticisi = FindAnyObjectByType<SesYoneticisi>();   // Bizim ek 4
        puanGeriBildirimi = GetComponent<PuanGeriBildirimi>();   // Bizim ek 5
    }

    void Update()
    {
        // Ders 46: Update'i iki metoda böldük, okunması kolay
        // Ders 48: bool zaten true/false olduğu için "== true" yazmaya gerek yok
        if (canControlPlayer)
        {
            RotatePlayer();
            BoostPlayer();
            JumpPlayer();       // Bizim ek 6
            CalculateFlips();   // Ders 49: kazadan sonra takla sayılmasın diye if'in içinde
        }
    }

    void RotatePlayer()
    {
        // Move eylemi Vector2 verir: x = sol(-1)/sağ(+1), y = aşağı(-1)/yukarı(+1)
        moveVector = moveAction.ReadValue<Vector2>();

        // Ders 39: dönüşü doğrudan değiştirmiyoruz, fizikle tork (dönme kuvveti) veriyoruz.
        // Sol = saat yönünün tersine (+), sağ = saat yönünde (-).
        if (moveVector.x < 0)
        {
            myRigidbody2D.AddTorque(torqueAmount);
        }
        else if (moveVector.x > 0)
        {
            myRigidbody2D.AddTorque(-torqueAmount);
        }
    }

    // Bizim ek 6: yerdeyken Space'e basılınca Kerem'in "yukarı"sına doğru ani itiş (Impulse = tek seferlik).
    // Yokuşta eğik durduğu için yokuşa dik zıplar, doğal görünür. Menüdeyken (timeScale 0) zıplamasın.
    void JumpPlayer()
    {
        if (jumpAction == null || Time.timeScale == 0f) return;
        if (jumpAction.WasPressedThisFrame() && zeminTemasi > 0)
        {
            myRigidbody2D.AddForce(transform.up * jumpForce, ForceMode2D.Impulse);
            if (sesYoneticisi != null) sesYoneticisi.Zipla();
        }
    }

    void BoostPlayer()
    {
        // Ders 46: yukarı ok (W) basılıyken pist Kerem'i daha hızlı iter, bırakınca normale döner.
        // Sadece Kerem pistin üstündeyken etkili; havadaki hızı değiştirmez.
        if (moveVector.y > 0)
        {
            surfaceEffector2D.speed = boostSpeed;
        }
        else
        {
            surfaceEffector2D.speed = baseSpeed;
        }
    }

    void CalculateFlips()
    {
        // Ders 49: rotation bir Quaternion (karmaşık); eulerAngles ile dereceye çevirip sadece z'yi alıyoruz.
        // Unity z açısını hep 0–360 arasında verir (357'den 2'ye atlar), toplam dönüşü tutmaz.
        float currentRotation = transform.rotation.eulerAngles.z;

        // Mathf.DeltaAngle iki açı arasındaki EN KISA farkı verir (350 ile 10 arası = 20).
        // Böylece 360→0 atlaması sorun olmaz; her karedeki küçük farkı toplarız.
        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);

        // || = "veya". Arkadan takla toplamı artırır, önden takla azaltır; ikisi de sayılır.
        // 360 yerine 340: oyuncuya biraz hoşgörü, 350 derece dönüp sayılmaması sinir bozar.
        if (totalRotation > 340 || totalRotation < -340)
        {
            totalRotation = 0;   // yeni takla için sıfırdan say
            // Ders 50: her takla puan (bizim ek 2: karaktere göre).
            // Bizim ek 5: kombo → aynı atlayışta 2. takla x2, 3. takla x3...
            taklaKombo++;
            int puan = flipScore * taklaKombo;
            scoreManager.AddScore(puan);
            if (puanGeriBildirimi != null)
            {
                if (taklaKombo == 1) puanGeriBildirimi.Goster("+" + puan, new Color(1f, 0.86f, 0.35f));
                else puanGeriBildirimi.Goster("+" + puan + "  x" + taklaKombo + "!", new Color(1f, 0.5f, 0.2f));
            }
            if (sesYoneticisi != null) sesYoneticisi.Takla();   // Bizim ek 4: vuuş
        }

        // En sonda: bir sonraki karede "önceki" bu karenin açısı olsun
        previousRotation = currentRotation;
    }

    // Ders 53: güçlendirmeyi oyuncunun kendisi uygular. Parametre olarak bütün PowerUpSO gelir,
    // değerleri getter metotlarıyla okuruz. (String karşılaştırma yazım hatasına açık; hoca da
    // "kaçınılması gereken bir şey" diyor ama basit tutuyor. Dosyadaki tür birebir "speed"/"torque" olmalı.)
    public void ActivatePowerUp(PowerUpSO powerUp)
    {
        powerUpParticles.Play();    // Ders 55: alınır alınmaz parçacık başlasın
        activePowerUpCount += 1;    // Ders 55

        if (powerUp.GetPowerUpType() == "speed")
        {
            // İkisi ayrı değişken: normal hız da boost hızı da artmalı
            baseSpeed += powerUp.GetValueChange();
            boostSpeed += powerUp.GetValueChange();
        }
        else if (powerUp.GetPowerUpType() == "torque")
        {
            torqueAmount += powerUp.GetValueChange();
        }

        // Bizim ek: güçlendirme alındığını yazıyla da söyle (sadece parçacık fark edilmiyordu)
        if (puanGeriBildirimi != null)
        {
            string anahtar = powerUp.GetPowerUpType() == "speed" ? "salep_guc" : "simit_guc";
            puanGeriBildirimi.Goster(Dil.Al(anahtar, Mathf.RoundToInt(powerUp.GetTime())), new Color(1f, 0.72f, 0.3f), 1.8f);
        }
    }

    // Ders 54: ActivatePowerUp'ın tersi: süre bitince PowerUpManager çağırır, eklenen değer geri çıkar.
    // (Hoca da diyor: kopyala-yapıştır, daha iyi yolları var ama şimdilik basit kalsın.)
    public void DeactivatePowerUp(PowerUpSO powerUp)
    {
        if (powerUp.GetPowerUpType() == "speed")
        {
            baseSpeed -= powerUp.GetValueChange();
            boostSpeed -= powerUp.GetValueChange();
        }
        else if (powerUp.GetPowerUpType() == "torque")
        {
            torqueAmount -= powerUp.GetValueChange();
        }

        // Ders 55: biri bitti; hiç aktif güçlendirme kalmadıysa parçacığı durdur
        activePowerUpCount -= 1;
        if (activePowerUpCount == 0)
        {
            powerUpParticles.Stop();
        }
    }

    // Bizim ek 5: zemine değme / ayrılma (SnowTrail ve KaymaSesi ile aynı Floor kontrolü)
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Floor")) return;
        zeminTemasi++;
        if (zeminTemasi > 1) return;   // zaten yerdeydik, yeni iniş değil

        // Havadan indik: takla attıysak ve tepsi zemine düz geldiyse bonus
        if (taklaKombo > 0 && canControlPlayer)
        {
            Vector2 zeminYonu = collision.GetContact(0).normal;          // zeminden yukarı bakan yön
            float aci = Vector2.Angle(transform.up, zeminYonu);          // Kerem'in "yukarı"sı ile farkı
            if (aci < temizInisAcisi)
            {
                scoreManager.AddScore(temizInisBonusu);
                if (puanGeriBildirimi != null)
                    puanGeriBildirimi.Goster(Dil.Al("temiz_inis", temizInisBonusu), new Color(0.75f, 0.92f, 1f));
            }
        }
        taklaKombo = 0;   // yere indik, kombo bitti
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.layer != LayerMask.NameToLayer("Floor")) return;
        zeminTemasi = Mathf.Max(0, zeminTemasi - 1);
    }

    // Bizim ek 2: seçilen karakterin değerlerini uygula (CharSelectManager çağırır, oyun başlamadan).
    // Güçlendirmeler bunların üstüne ekler/çıkarır, yani salep Muhtar'ı da hızlandırır.
    public void SetCharacter(CharacterSO character)
    {
        if (character == null) return;
        torqueAmount = character.GetTorqueAmount();
        baseSpeed = character.GetBaseSpeed();
        boostSpeed = character.GetBoostSpeed();
        flipScore = character.GetFlipScore();
        // Start'tan önce de çağrılabilsin diye Rigidbody'yi burada da al
        if (myRigidbody2D == null) myRigidbody2D = GetComponent<Rigidbody2D>();
        myRigidbody2D.gravityScale = character.GetGravityScale();
        myRigidbody2D.angularDamping = character.GetAngularDamping();
        // Bizim ek 6: oyun başında ipucu
        var geri = GetComponent<PuanGeriBildirimi>();
        // Ek 16: ilk oyunda alttaki kontrol şeridi öğretiyor; balon sadece şerit gösterilmişse hatırlatma
        if (geri != null && PlayerPrefs.GetInt("IpucuGosterildi", 0) == 1) geri.Goster(Dil.Al("zipla_ipucu"), Color.white, 2.5f);
    }

    // Ders 48: public → CrashDetector gibi başka scriptler çağırabilir.
    // Değişkeni public yapmak yerine metotla değiştiriyoruz; ileride buraya ekstra kod eklenebilir.
    public void DisableControls()
    {
        canControlPlayer = false;
    }
}
