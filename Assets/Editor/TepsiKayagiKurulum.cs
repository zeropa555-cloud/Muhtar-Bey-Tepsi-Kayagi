// ============================================================================
// Muhtar Bey: Tepsi Kayağı · TepsiKayagiKurulum.cs
// Mekanik: Editör aracı (Tepsi Kayağı > Sahneyi Kur): sahneyi, objeleri ve ayarları ders ders kodla
//          kurar.
// Neden:   Sahne tekrar kurulabilir olsun, elle yapılan ayarlar ezilmesin; her ders yeni bir adım
//          ekler.
// ============================================================================

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;   // Ders 50: CanvasScaler, GraphicRaycaster
using TMPro;           // Ders 50: TextMeshProUGUI

// Muhtar Bey: Tepsi Kayağı — kurulum aracı (Udemy "Snow Surfer" bölümü, bizim sürüm).
// Menü: Tepsi Kayağı → Sahneyi Kur. Her ders yeni bir adım ekler.
// Tekrar basılabilir: eksik olanı ekler, var olan objeye, konumuna ve elle yaptığın ayarlara dokunmaz.
public static class TepsiKayagiKurulum
{
    const string ArtYolu = "Assets/Art/";
    const string PistYolu = ArtYolu + "Pist/";
    const string ProfilYolu = PistYolu + "Kar Sprite Shape Profili.asset";
    const string KarTopuYolu = ArtYolu + "Nesneler/kar_topu.png";
    const string KeremYolu = ArtYolu + "Karakter/kerem.png";
    const string KarakterYolu = ArtYolu + "Karakter/";   // Ders 57
    const string FenerYolu = ArtYolu + "Nesneler/fener_bitis.png";
    static readonly Color Gokyuzu = new Color(0.70f, 0.80f, 0.89f);

    [MenuItem("Tepsi Kayağı/Sahneyi Kur", false, 0)]
    public static void SahneyiKur()
    {
        // --- Ders 33: Sprite Shape (pist) ---
        PistDokulariniAyarla();
        var profil = KarProfili();
        Seviye(profil);
        Kamera();

        // --- Ders 34: Edge Collider + yuvarlanan top ---
        PistCarpistirici();
        KarTopu();

        // --- Ders 35: Cinemachine takip kamerası ---
        TakipKamerasi();

        // --- Ders 36: Oyuncu karakteri (Kerem) ---
        OyuncuKur();

        // --- Ders 37: Surface Effector 2D (pist Kerem'i iter) ---
        PistItici();

        // --- Ders 38: Input System + PlayerController ---
        OyuncuKontrolu();

        // --- Ders 39: Kerem'i döndürme (tork + açısal sönümleme) ---
        DonmeAyarlari();

        // --- Ders 40: Bitiş çizgisi (fener) + kaza algılayıcı ---
        KatmanlariKur();
        BitisCizgisi();
        KazaAlgilayici();

        // --- Ders 41: SceneManager ile yeniden başlatma + bitiş çarpıştırıcısını direğe daralt ---
        SahneListesi();
        FenerCarpistirici();
        DolguHesabiDuzelt();   // düzeltme: "Fill tessellation (C# Job)" uyarısı
        TitremeDuzelt();       // düzeltme: kamera takip ederken Kerem'in titremesi

        // --- Ders 43: Parçacık sistemleri (bitiş konfetisi + kaza kar tozu/baklava kırıntısı) ---
        Parcaciklar();

        // --- Ders 44: Parçacıkları kodla tetikleme (+ bizim eklememiz: iniş kar tozu) ---
        ParcacikBagla();
        InisKarTozuKur();

        // --- Ders 45: Ayar ve süsleme (bulutlar, mahalle süsleri, "Çevre" altında) ---
        CevreKur();

        // --- Ders 47: Kar izi (yerdeyken tepsinin arkasından kar, OnCollisionEnter/Exit) ---
        KarIziKur();

        // --- Ders 50: Puan yazısı (Canvas + TextMeshPro + ScoreManager) ---
        SkorArayuzuKur();

        // --- Ders 51: Yazı tipi (Paytone One, OFL) + gradyan, dış çizgi, gölge ---
        YaziTipiKur();

        // --- Ders 52: ScriptableObject güçlendirme verileri (Assets/PowerUps) ---
        GuclendirmeVerileri();

        // --- Ders 53: Toplanabilir güçlendirmeler (çay = hız, simit = dönme) + PowerUpManager ---
        GuclendirmeNesneleri();

        // --- Ders 55: Güçlendirme parçacıkları (aktifken Kerem'den sıcak kıvılcım) ---
        GuclendirmeParcaciklari();

        // --- Ders 57: Karakter seçim menüsü (Select Canvas, yatay düzen grubu, iki düğme) ---
        KarakterSecimMenusu();

        // --- Ders 58: Düğmelerin OnClick'i (CharSelectManager), Muhtar görseli, oyun başında duraklatma ---
        KarakterSecimiBagla();

        // --- Bizim ek 1: Katmanlı arka plan (İstanbul silüeti, mahalle evleri, duvar, güneş) ---
        ArkaPlanKur();

        // --- Bizim ek 2: Karakterler farklı oynasın (CharacterSO + düğmelerde açıklama) ---
        KarakterDegerleri();

        // --- Bizim ek 3: Sonuç ekranı + en iyi skor ---
        SonucEkraniKur();

        // --- Bizim ek 4: Sesler (efektler, kayma döngüsü, rüzgâr) ---
        SesKur();

        // --- Bizim ek 5: Uçan puan yazısı (kombo, temiz iniş) ---
        PuanGeriBildirimiKur();

        // --- Bizim ek 6: Engeller (zıplanarak aşılan konteyner/bank, yavaşlatan kar yığını) ---
        EngelleriKur();

        // --- Bizim ek 7: Ana menü (hareketli arka plan, kar yağışı, ayarlar) + duraklat (Esc) ---
        AnaMenuKur();
        MenuKarakterleriKur();   // ek 7b: karakterler ayrı katman, menüde kayıyorlar
        DuraklatKur();

        // --- Bizim ek 8: ChatGPT düğme seti + ikonlar, düğme animasyonları, menü girişi ---
        ArayuzStili();
        ArayuzHizala();   // ek 8b: ikonlar kar kapağının altında kalmasın, aralıklar eşit olsun
        PanelGorselleri();   // ek 9: buzlu kart, başlık şeridi, kartopu kaydırıcı, ses ikonları
        KarakterKartlari();  // ek 9b: seçim kartları uzun düğme resmiyle "kanat" gibi duruyordu
        AyarlarVeDil();      // ek 10: ayarlar kendi Canvas'ında (duraklatmadan da açılır) + Türkçe/English
        SonucDuzelt();       // ek 10c: sonuç kartında başlık şeride, İngilizce yazılar düğmeye sığsın
        IkonDuzeniEkle();    // ek 10d: ikon + yazı, yazı değişince (dil, sayı) kendini yeniden ortalasın
        DilIkonuEkle();      // ek 10e: Dil satırına dünya ikonu (ses ve rüzgâr ikonlarının hizasında)
        KameraSiniriKur();   // ek 11: kamera pistin sol ucunun ötesini göstermesin
        KameraSinirlayici(); // ek 11b: Cinemachine Confiner 2D ile (asıl çözüm)
        MuzikKur();          // ek 12: menü + oyun müziği, ayarlara Müzik kaydırıcısı
        YildizlarKur();      // ek 13: sonuç kartında 3 yıldız, seçim kartında karakterin en çok yıldızı
        KartYildizHizala();  // ek 13b: seçim kartında yıldızlar küçük ve tepsiye sıkışıktı
        IlerlemeKur();       // ek 14: üstte iskeleye kalan yol çubuğu (karakter rozeti + en uzak bayrağı)
        OyunHissiKur();      // ek 15: kazada sarsıntı, bitişte ağır çekim, hızlanınca kamera uzaklaşır
        KontrolIpucuKur();   // ek 16: ilk oyunda alttaki kontroller şeridi

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Tepsi Kayağı] Sahne kuruldu. Pisti şekillendirmek için 'Seviye Sprite Şekli'ni seç → Inspector'da Edit Spline.");
    }

    // ---------------- Ders 33 ----------------

    // Pist kenarı: sprite, 150 PPU (kar şeridi yaklaşık 2 birim kalınlık).
    // Dolgu ve derin dolgu: sarma modu Repeat — yoksa doku şeklin her yerine gerilir (dersteki uyarı).
    static void PistDokulariniAyarla()
    {
        SpriteAyarla(PistYolu + "pist_kenar.png", 150f, TextureWrapMode.Clamp);
        SpriteAyarla(PistYolu + "pist_dolgu.png", 100f, TextureWrapMode.Repeat);
        SpriteAyarla(PistYolu + "pist_derin.png", 100f, TextureWrapMode.Repeat);
    }

    static void SpriteAyarla(string yol, float ppu, TextureWrapMode sarma)
    {
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp == null) { Debug.LogWarning("[Tepsi Kayağı] Görsel yok: " + yol); return; }
        bool degisti = false;
        if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; degisti = true; }
        if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; degisti = true; }
        if (!Mathf.Approximately(imp.spritePixelsPerUnit, ppu) && Mathf.Approximately(imp.spritePixelsPerUnit, 100f))
        { imp.spritePixelsPerUnit = ppu; degisti = true; }   // elle değiştirdiysen ezme
        if (imp.wrapMode != sarma) { imp.wrapMode = sarma; degisti = true; }
        if (imp.mipmapEnabled) { imp.mipmapEnabled = false; degisti = true; }
        if (degisti) imp.SaveAndReimport();
    }

    // Kendi Sprite Shape Profilimiz (varsayılan profili bozmamak için, derste olduğu gibi).
    // Ders 33 düzeltme: kar şeridi sadece üst yüzeyde (-60..60 derece; Unity örneklerinde 0 = üst).
    // Yanlar ve alt kenarsız kalır, sadece dolgu görünür (yoksa yanlarda ve altta ters kar çıkıyordu).
    // Dolgu = koyu toprak (pist_derin): taş dolgu eğimli kenardaki taşlarla hizalanmıyor, kırık taşlar
    // ve boşluklar gibi görünüyordu. Taşlar artık sadece kenar şeridinde.
    const float UstAciBas = -60f, UstAciSon = 60f;

    static SpriteShape KarProfili()
    {
        var kenar = AssetDatabase.LoadAssetAtPath<Sprite>(PistYolu + "pist_kenar.png");
        var tasDolgu = AssetDatabase.LoadAssetAtPath<Texture2D>(PistYolu + "pist_dolgu.png");
        var toprak = AssetDatabase.LoadAssetAtPath<Texture2D>(PistYolu + "pist_derin.png");

        var profil = AssetDatabase.LoadAssetAtPath<SpriteShape>(ProfilYolu);
        if (profil == null)
        {
            profil = ScriptableObject.CreateInstance<SpriteShape>();
            profil.angleRanges = new List<AngleRange> { UstAralik(kenar) };
            profil.fillTexture = toprak;
            AssetDatabase.CreateAsset(profil, ProfilYolu);
            AssetDatabase.SaveAssets();
            return profil;
        }

        // Profil var. Sadece ilk sürümün (ders 33) değerleri hâlâ duruyorsa düzelt; elle yaptığına dokunma.
        bool degisti = false;
        var araliklar = profil.angleRanges;
        if (araliklar != null && araliklar.Count == 1 &&
            Mathf.Approximately(araliklar[0].start, -180f) && Mathf.Approximately(araliklar[0].end, 180f))
        {
            Undo.RecordObject(profil, "Kar profili");
            profil.angleRanges = new List<AngleRange> { UstAralik(kenar) };
            degisti = true;
        }
        if (profil.fillTexture == tasDolgu && toprak != null)
        {
            Undo.RecordObject(profil, "Kar profili");
            profil.fillTexture = toprak;
            degisti = true;
        }
        if (degisti)
        {
            EditorUtility.SetDirty(profil);
            AssetDatabase.SaveAssets();
            Debug.Log("[Tepsi Kayağı] Kar profili güncellendi: kar sadece üstte, dolgu koyu toprak.");
        }
        return profil;
    }

    static AngleRange UstAralik(Sprite kenar)
    {
        var aralik = new AngleRange { start = UstAciBas, end = UstAciSon, order = 0, sprites = new List<Sprite>() };
        if (kenar != null) aralik.sprites.Add(kenar);
        return aralik;
    }

    // "Seviye Sprite Şekli": kapalı şekil. Başlangıç için birkaç tepeli kısa bir yokuş;
    // asıl pisti sen Edit Spline ile çizeceksin (dersin meydan okuması). Varsa dokunmaz.
    static void Seviye(SpriteShape profil)
    {
        var go = GameObject.Find("Seviye Sprite Şekli");
        if (go != null)
        {
            var mevcut = go.GetComponent<SpriteShapeController>();
            if (mevcut != null && mevcut.spriteShape == null) { Undo.RecordObject(mevcut, "Profil"); mevcut.spriteShape = profil; }
            if (mevcut != null) mevcut.RefreshSpriteShape();   // profil değiştiyse hemen yeniden çiz
            return;
        }

        go = new GameObject("Seviye Sprite Şekli");
        Undo.RegisterCreatedObjectUndo(go, "Seviye");
        var ssc = go.AddComponent<SpriteShapeController>();
        ssc.spriteShape = profil;

        var sp = ssc.spline;
        sp.Clear();
        sp.isOpenEnded = false;
        // Üst yüzey (soldan sağa): kayılacak yokuş. Sonra alt köşeler.
        Vector3[] noktalar =
        {
            new Vector3(-20f, 4f), new Vector3(-6f, 2f), new Vector3(4f, -1.5f),
            new Vector3(12f, -0.5f), new Vector3(22f, -4f), new Vector3(36f, -5f),
            new Vector3(36f, -20f), new Vector3(-20f, -20f),
        };
        for (int i = 0; i < noktalar.Length; i++) sp.InsertPointAt(i, noktalar[i]);
        // Üst yüzeyin iç noktaları yumuşak (Continuous); uçlar ve alt köşeler keskin.
        for (int i = 1; i <= 4; i++)
        {
            sp.SetTangentMode(i, ShapeTangentMode.Continuous);
            sp.SetLeftTangent(i, new Vector3(-3f, 0f));
            sp.SetRightTangent(i, new Vector3(3f, 0f));
        }

        // URP 2D varsayılan sprite materyali (menüden oluşturunca gelenle aynı).
        var ssr = go.GetComponent<SpriteShapeRenderer>();
        if (ssr != null && ssr.sharedMaterial == null)
        {
            var gecici = new GameObject("gecici").AddComponent<SpriteRenderer>();
            ssr.sharedMaterial = gecici.sharedMaterial;
            Object.DestroyImmediate(gecici.gameObject);
        }
        ssc.RefreshSpriteShape();
    }

    // Görseller kameraya büyük geldiği için boyut 10 (derste olduğu gibi); arka plan gökyüzü mavisi.
    // Sadece Unity'nin varsayılan değerleri duruyorsa değiştirir.
    static void Kamera()
    {
        var cam = Camera.main;
        if (cam == null) return;
        Undo.RecordObject(cam, "Kamera");
        if (cam.orthographic && Mathf.Approximately(cam.orthographicSize, 5f)) cam.orthographicSize = 10f;
        if (cam.clearFlags != CameraClearFlags.SolidColor) cam.clearFlags = CameraClearFlags.SolidColor;
        var c = cam.backgroundColor;
        bool varsayilan = c.r < 0.35f && c.g < 0.35f && c.b < 0.5f;   // Unity'nin koyu mavisi
        if (varsayilan) cam.backgroundColor = Gokyuzu;
    }

    // ---------------- Ders 34 ----------------

    // Edge Collider 2D: Sprite Shape Controller çarpıştırıcıyı spline'a göre kendisi günceller.
    // Bizim farkımız: kar şeridi spline'ın tam ortasına oturuyor, karın üst yüzeyi ortadan
    // şerit yüksekliğinin ~%35'i kadar yukarıda. Controller'ın Collider > Offset değeri
    // çarpıştırıcıyı şeridin içinde kaydırıyor (+ = karın üstüne doğru); 0.35 ile top/Kerem karın
    // üstünde kayar, karın içine gömülmez. Hâlâ 0 ise ayarlar, elle verdiğin değere dokunmaz.
    const float KarUstuOffset = 0.35f;

    static void PistCarpistirici()
    {
        var go = GameObject.Find("Seviye Sprite Şekli");
        var ssc = go != null ? go.GetComponent<SpriteShapeController>() : null;
        if (ssc == null) return;

        var kenar = go.GetComponent<EdgeCollider2D>();
        if (kenar == null)
        {
            kenar = Undo.AddComponent<EdgeCollider2D>(go);
            kenar.edgeRadius = 0f;   // hoca görmek için büyütüp sonra 0 yapıyor; 0 = top kara değer
        }
        if (Mathf.Approximately(ssc.colliderOffset, 0f))
        {
            Undo.RecordObject(ssc, "Collider offset");
            ssc.colliderOffset = KarUstuOffset;
        }
        ssc.autoUpdateCollider = true;
        ssc.RefreshSpriteShape();
    }

    // Kursun "Ball"ı = bizde kar topu. Hocanın Physics → Dynamic Sprite kısayolunun yaptığı:
    // SpriteRenderer + Rigidbody2D (Dynamic, yerçekimi 1) + CircleCollider2D.
    // Pistin sol üst ucunun biraz sağına ve yukarısına konur; yoksa oluşturur, varsa dokunmaz.
    static void KarTopu()
    {
        SpriteAyarla(KarTopuYolu, 256f, TextureWrapMode.Clamp);   // 256 px → 1 birim çap
        // Ders 36'da kar topu Player'a dönüştü: Player varsa topu yeniden yaratma.
        if (GameObject.Find("Kar Topu") != null || GameObject.Find("Player") != null) return;

        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(KarTopuYolu);
        var go = new GameObject("Kar Topu");
        Undo.RegisterCreatedObjectUndo(go, "Kar Topu");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 5;   // pistin önünde
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
        go.AddComponent<CircleCollider2D>();   // boyutu sprite'tan otomatik alır

        go.transform.position = PistBaslangici() + new Vector3(3f, 3f, 0f);
    }

    // Pistin en soldaki üst noktası (dünya konumu). Spline'ı elle değiştirdiysen de doğru yeri bulur.
    static Vector3 PistBaslangici()
    {
        var go = GameObject.Find("Seviye Sprite Şekli");
        var ssc = go != null ? go.GetComponent<SpriteShapeController>() : null;
        if (ssc == null) return Vector3.zero;
        var sp = ssc.spline;
        int n = sp.GetPointCount();
        if (n == 0) return go.transform.position;
        float minX = float.MaxValue;
        for (int i = 0; i < n; i++) minX = Mathf.Min(minX, sp.GetPosition(i).x);
        Vector3 en = sp.GetPosition(0); bool bulundu = false;
        for (int i = 0; i < n; i++)
        {
            var p = sp.GetPosition(i);
            if (p.x - minX < 0.5f && (!bulundu || p.y > en.y)) { en = p; bulundu = true; }
        }
        return go.transform.TransformPoint(en);
    }

    // ---------------- Ders 35 ----------------

    // Cinemachine paketini kurar, sonra kar topunu takip eden kamerayı kurar (Mahalle Postası'nda çalışan yol).
    // Paket yokken de bu dosya derlensin diye Cinemachine türlerine adıyla (reflection) erişiyoruz.
    // Hocanın ayarları: Lens Orthographic Size 10, Position Control = Follow, Follow Offset X = 10
    // (kamera ileri baksın, pistin devamı görünsün). Kamera varsa yeniden kurmaz, ayarlarına dokunmaz.
    static void TakipKamerasi()
    {
        System.Type cmKameraTipi = TipBul("Unity.Cinemachine.CinemachineCamera");
        if (cmKameraTipi == null)
        {
            UnityEditor.PackageManager.Client.Add("com.unity.cinemachine");
            Debug.LogWarning("[Tepsi Kayağı] Cinemachine paketi kuruluyor. Kurulum ve derleme bitince " +
                             "'Tepsi Kayağı > Sahneyi Kur'a BİR KEZ DAHA bas (takip kamerası o zaman kurulur).");
            return;
        }

        // Main Camera'ya Cinemachine Brain: hangi Cinemachine kamerasının kullanılacağını yönetir.
        Camera kam = Camera.main;
        System.Type beyinTipi = TipBul("Unity.Cinemachine.CinemachineBrain");
        if (kam != null && beyinTipi != null && kam.GetComponent(beyinTipi) == null)
            Undo.AddComponent(kam.gameObject, beyinTipi);

        if (Object.FindFirstObjectByType(cmKameraTipi) != null) return;   // var: dokunma

        var hedef = GameObject.Find("Player");
        if (hedef == null) hedef = GameObject.Find("Kar Topu");
        var go = new GameObject("CinemachineCamera");
        Undo.RegisterCreatedObjectUndo(go, "Cinemachine kamera");
        go.transform.position = new Vector3(0f, 0f, -10f);   // hocanın uyarısı: z = 0 olursa kamera hiçbir şey görmez
        var cm = Undo.AddComponent(go, cmKameraTipi);

        // Lens > Orthographic Size = 10
        var lensAlani = cmKameraTipi.GetField("Lens");
        if (lensAlani != null)
        {
            object lens = lensAlani.GetValue(cm);
            var boyut = lens.GetType().GetField("OrthographicSize");
            if (boyut != null) { boyut.SetValue(lens, 10f); lensAlani.SetValue(cm, lens); }
        }

        // Tracking Target = Kar Topu
        var takip = cmKameraTipi.GetProperty("Follow");
        if (takip != null && hedef != null) takip.SetValue(cm, hedef.transform);

        // Position Control = Follow (dönüşü değil sadece konumu takip eder) + Follow Offset X = 10
        System.Type takipTipi = TipBul("Unity.Cinemachine.CinemachineFollow");
        if (takipTipi != null)
        {
            var takipBileseni = Undo.AddComponent(go, takipTipi);
            var ofset = takipTipi.GetField("FollowOffset");
            if (ofset != null) ofset.SetValue(takipBileseni, new Vector3(10f, 0f, -10f));
        }

        if (kam != null) go.transform.SetSiblingIndex(kam.transform.GetSiblingIndex() + 1);
        Debug.Log("[Tepsi Kayağı] CinemachineCamera kuruldu: Kar Topu'nu takip ediyor (Size 10, Follow Offset X 10).");
    }

    static System.Type TipBul(string tamAd)
    {
        foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(tamAd);
            if (t != null) return t;
        }
        return null;
    }

    // ---------------- Ders 36 ----------------

    // Hoca topu oyuncuya çeviriyor: Circle Collider ve Sprite Renderer kaldırılıyor, Rigidbody 2D kalıyor,
    // adı "Player". Görsel ayrı bir çocuk objede ("Kerem Sprite") duruyor ki görseli oyuncuyu etkilemeden
    // kaydırıp döndürebilelim. Sorting Order 10: Kerem pistin önünde görünür.
    // Çarpıştırıcı: yatay Capsule Collider 2D, tepsinin alfa sınırından hesaplandı
    // (kerem.png 714×811, 270 PPU → 3 birim boy; tepsi 703 px genişlik, y 725–805 px).
    // Varsa hiçbir şeye dokunmaz; ayarlarını elle değiştirebilirsin.
    static void OyuncuKur()
    {
        SpriteAyarla(KeremYolu, 270f, TextureWrapMode.Clamp);

        var player = GameObject.Find("Player");
        if (player == null)
        {
            var top = GameObject.Find("Kar Topu");
            if (top != null)
            {
                player = top;
                Undo.RecordObject(player, "Player");
                player.name = "Player";
                var daire = player.GetComponent<CircleCollider2D>();
                if (daire != null) Undo.DestroyObjectImmediate(daire);
                var eskiGorsel = player.GetComponent<SpriteRenderer>();
                if (eskiGorsel != null) Undo.DestroyObjectImmediate(eskiGorsel);
            }
            else
            {
                player = new GameObject("Player");
                Undo.RegisterCreatedObjectUndo(player, "Player");
                player.transform.position = PistBaslangici() + new Vector3(3f, 4f, 0f);
            }
        }

        if (player.GetComponent<Rigidbody2D>() == null)
        {
            var rb = Undo.AddComponent<Rigidbody2D>(player);
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = 1f;
        }

        if (player.transform.Find("Kerem Sprite") == null)
        {
            var gorsel = new GameObject("Kerem Sprite");
            Undo.RegisterCreatedObjectUndo(gorsel, "Kerem Sprite");
            gorsel.transform.SetParent(player.transform, false);   // konum/dönüş/ölçek sıfır = Reset
            var sr = gorsel.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(KeremYolu);
            sr.sortingOrder = 10;
        }

        if (player.GetComponent<CapsuleCollider2D>() == null)
        {
            var kapsul = Undo.AddComponent<CapsuleCollider2D>(player);
            kapsul.direction = CapsuleDirection2D.Horizontal;
            kapsul.size = new Vector2(2.6f, 0.35f);
            kapsul.offset = new Vector2(0f, -1.33f);
        }

        // Hocanın düzeni: Cinemachine kamerasına ne yaptığını anlatan bir ad.
        System.Type cmKameraTipi = TipBul("Unity.Cinemachine.CinemachineCamera");
        var cm = cmKameraTipi != null ? Object.FindFirstObjectByType(cmKameraTipi) as Component : null;
        if (cm != null && cm.gameObject.name == "CinemachineCamera")
        {
            Undo.RecordObject(cm.gameObject, "Ad");
            cm.gameObject.name = "Takip Kamerası";
        }
    }

    // ---------------- Ders 37 ----------------

    // Yerçekimine güvenirsek Kerem yokuş aşağı çok hızlı, yokuş yukarı çok yavaş gider ve takılır.
    // Surface Effector 2D pisti yürüyen bant gibi yapar: üstündeki her şeyi sabit hızla sağa iter.
    // Hocanın son değerleri: Speed 15, Force Scale 1 (yerçekimine rağmen hep aynı hız),
    // Edge Collider'da "Used By Effector" açık (hangi çarpıştırıcıyı kullanacağını bilsin).
    // Player: Collision Detection = Continuous (hızlıyken pistin içinden geçmesin), Gravity Scale 0.9
    // (biraz daha uzun havada kalma). Sadece varsayılanlar duruyorsa değiştirir; senin değerlerine dokunmaz.
    static void PistItici()
    {
        var pist = GameObject.Find("Seviye Sprite Şekli");
        if (pist != null)
        {
            var kenar = pist.GetComponent<EdgeCollider2D>();
            if (kenar != null && !kenar.usedByEffector)
            {
                Undo.RecordObject(kenar, "Used By Effector");
                kenar.usedByEffector = true;
            }
            if (pist.GetComponent<SurfaceEffector2D>() == null)
            {
                var itici = Undo.AddComponent<SurfaceEffector2D>(pist);
                itici.speed = 15f;
                itici.forceScale = 1f;
            }
        }

        var player = GameObject.Find("Player");
        var rb = player != null ? player.GetComponent<Rigidbody2D>() : null;
        if (rb != null)
        {
            Undo.RecordObject(rb, "Player fizik");
            if (rb.collisionDetectionMode == CollisionDetectionMode2D.Discrete)
                rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            if (Mathf.Approximately(rb.gravityScale, 1f)) rb.gravityScale = 0.9f;
        }
    }

    // ---------------- Ders 38 ----------------

    // PlayerController script'ini Player'a ekler (yoksa). Script Assets/Scripts/PlayerController.cs.
    static void OyuncuKontrolu()
    {
        var player = GameObject.Find("Player");
        if (player != null && player.GetComponent<PlayerController>() == null)
            Undo.AddComponent<PlayerController>(player);
    }

    // ---------------- Ders 39 ----------------

    // Hocanın son değerleri: Torque Amount 10, Rigidbody 2D Angular Damping 15
    // (havada dönme hızı sürekli artmasın, "ölüm sarmalı" olmasın).
    // Sadece hâlâ varsayılan duruyorsa değiştirir (torque 1, damping 0.05); senin değerlerine dokunmaz.
    static void DonmeAyarlari()
    {
        var player = GameObject.Find("Player");
        if (player == null) return;

        var pc = player.GetComponent<PlayerController>();
        if (pc != null)
        {
            var so = new SerializedObject(pc);
            var tork = so.FindProperty("torqueAmount");
            if (tork != null && Mathf.Approximately(tork.floatValue, 1f))
            {
                tork.floatValue = 10f;
                so.ApplyModifiedProperties();
            }
        }

        var rb = player.GetComponent<Rigidbody2D>();
        if (rb != null && rb.angularDamping < 0.1f)
        {
            Undo.RecordObject(rb, "Angular Damping");
            rb.angularDamping = 15f;
        }
    }

    // ---------------- Ders 40 ----------------

    // Hocanın katmanları: 6 = Player, 7 = Floor. Kodda adla aranıyor (LayerMask.NameToLayer),
    // sıra numarası önemli değil. Player (ve çocukları) → Player, pist → Floor.
    static void KatmanlariKur()
    {
        int oyuncuK = KatmanEkle("Player", 6);
        int zeminK = KatmanEkle("Floor", 7);

        var player = GameObject.Find("Player");
        if (player != null && oyuncuK >= 0)
            foreach (var t in player.GetComponentsInChildren<Transform>(true))
                if (t.gameObject.layer == 0) { Undo.RecordObject(t.gameObject, "Katman"); t.gameObject.layer = oyuncuK; }

        var pist = GameObject.Find("Seviye Sprite Şekli");
        if (pist != null && zeminK >= 0 && pist.layer == 0) { Undo.RecordObject(pist, "Katman"); pist.layer = zeminK; }
    }

    // Katman zaten varsa numarasını verir; yoksa tercih edilen boş yuvaya, o doluysa ilk boş yuvaya yazar.
    static int KatmanEkle(string ad, int tercih)
    {
        int var_ = LayerMask.NameToLayer(ad);
        if (var_ >= 0) return var_;
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var katmanlar = tm.FindProperty("layers");
        int yuva = -1;
        if (string.IsNullOrEmpty(katmanlar.GetArrayElementAtIndex(tercih).stringValue)) yuva = tercih;
        else
            for (int i = 8; i < 32; i++)
                if (string.IsNullOrEmpty(katmanlar.GetArrayElementAtIndex(i).stringValue)) { yuva = i; break; }
        if (yuva < 0) { Debug.LogWarning("[Tepsi Kayağı] Boş katman yuvası yok: " + ad); return -1; }
        katmanlar.GetArrayElementAtIndex(yuva).stringValue = ad;
        tm.ApplyModifiedProperties();
        return yuva;
    }

    // Kursun bitiş direği = bizde kırmızı flamalı sokak feneri (87 PPU → ~5.5 birim boy, Kerem 3 birim).
    // Box Collider 2D: tetikleyici (Kerem çarpıp durmasın, sadece geçtiği algılansın),
    // Y boyu 50 (Kerem havadayken de algılansın). Pistin sağ ucunun 4 birim gerisine, karın üstüne konur.
    // Varsa dokunmaz; yerini elle değiştirebilirsin.
    static void BitisCizgisi()
    {
        SpriteAyarla(FenerYolu, 87f, TextureWrapMode.Clamp);
        if (GameObject.Find("Bitiş Çizgisi") != null) return;

        var go = new GameObject("Bitiş Çizgisi");
        Undo.RegisterCreatedObjectUndo(go, "Bitiş Çizgisi");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(FenerYolu);
        sr.sortingOrder = 1;   // pistin önünde, Kerem'in (10) arkasında
        var kutu = go.AddComponent<BoxCollider2D>();   // boyutu sprite'tan alır
        kutu.isTrigger = true;
        kutu.size = new Vector2(kutu.size.x, 50f);
        go.AddComponent<FinishLine>();

        var bitis = PistBitisi();
        float yariBoy = sr.sprite != null ? sr.sprite.bounds.extents.y : 2.7f;
        go.transform.position = new Vector3(bitis.x - 4f, bitis.y + 0.4f + yariBoy, 0f);
    }

    // Pistin en sağdaki üst noktası (dünya konumu).
    static Vector3 PistBitisi()
    {
        var go = GameObject.Find("Seviye Sprite Şekli");
        var ssc = go != null ? go.GetComponent<SpriteShapeController>() : null;
        if (ssc == null) return Vector3.zero;
        var sp = ssc.spline;
        int n = sp.GetPointCount();
        if (n == 0) return go.transform.position;
        float maxX = float.MinValue;
        for (int i = 0; i < n; i++) maxX = Mathf.Max(maxX, sp.GetPosition(i).x);
        Vector3 en = sp.GetPosition(0); bool bulundu = false;
        for (int i = 0; i < n; i++)
        {
            var p = sp.GetPosition(i);
            if (maxX - p.x < 0.5f && (!bulundu || p.y > en.y)) { en = p; bulundu = true; }
        }
        return go.transform.TransformPoint(en);
    }

    // Kafaya tetikleyici Circle Collider 2D (kafa zeminde kaymasın diye tetikleyici) + CrashDetector.
    // Konum kerem.png'nin saç+yüz bölgesinden: offset (0.3, 1.0), yarıçap 0.5 (270 PPU).
    static void KazaAlgilayici()
    {
        var player = GameObject.Find("Player");
        if (player == null) return;

        bool kafaVar = false;
        foreach (var c in player.GetComponents<CircleCollider2D>()) if (c.isTrigger) kafaVar = true;
        if (!kafaVar)
        {
            var kafa = Undo.AddComponent<CircleCollider2D>(player);
            kafa.isTrigger = true;
            kafa.offset = new Vector2(0.3f, 1.0f);
            kafa.radius = 0.5f;
        }
        if (player.GetComponent<CrashDetector>() == null) Undo.AddComponent<CrashDetector>(player);
    }

    // ---------------- Ders 41 ----------------

    // Scripts SceneManager.LoadScene(0) ile 0 numaralı sahneyi yükler: açık sahne Build Profiles >
    // Scene List'te 0. sırada olmalı. Listede yoksa başa ekler; varsa dokunmaz.
    static void SahneListesi()
    {
        string yol = EditorSceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(yol)) return;
        var liste = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (liste.Exists(s => s.path == yol)) return;
        liste.Insert(0, new EditorBuildSettingsScene(yol, true));
        EditorBuildSettings.scenes = liste.ToArray();
    }

    // Hoca bitiş çarpıştırıcısını sadece direğe daraltıyor (oyuncu dokunmadan bitmesin).
    // Bizim fenerde direk görselin ortasının biraz solunda (x 43–69 px / 153, 87 PPU):
    // genişlik 0.4, offset x -0.24. Sadece kutu hâlâ görselin tam genişliğindeyse değiştirir.
    static void FenerCarpistirici()
    {
        var fener = GameObject.Find("Bitiş Çizgisi");
        var kutu = fener != null ? fener.GetComponent<BoxCollider2D>() : null;
        var sr = fener != null ? fener.GetComponent<SpriteRenderer>() : null;
        if (kutu == null || sr == null || sr.sprite == null) return;
        if (Mathf.Abs(kutu.size.x - sr.sprite.bounds.size.x) > 0.05f) return;   // elle değiştirdin: dokunma
        Undo.RecordObject(kutu, "Fener çarpıştırıcısı");
        kutu.size = new Vector2(0.4f, kutu.size.y);
        kutu.offset = new Vector2(-0.24f, kutu.offset.y);
    }

    // Düzeltme (ders 41 sonrası): Sprite Shape'in "Fill Tessellation (C# Job)" dolgu hesaplayıcısı bizim
    // uzun, rampalı pistte hata verip Unity'nin varsayılan hesaplayıcısına geçiyor ve her seviye
    // yeniden başlayışında sarı uyarı basıyor. Görüntü aynı; bu kutuyu kapatınca doğrudan varsayılan
    // hesaplayıcı kullanılır, uyarı gider. (Kutu: Seviye Sprite Şekli > Sprite Shape Controller > Fill.)
    static void DolguHesabiDuzelt()
    {
        var go = GameObject.Find("Seviye Sprite Şekli");
        var ssc = go != null ? go.GetComponent<SpriteShapeController>() : null;
        if (ssc == null) return;
        var so = new SerializedObject(ssc);
        var ayar = so.FindProperty("m_UTess2D");
        if (ayar != null && ayar.boolValue)
        {
            ayar.boolValue = false;
            so.ApplyModifiedProperties();
            ssc.RefreshSpriteShape();
        }
    }

    // Düzeltme: Kerem kamerada titriyordu. Sebep: fizik sabit adımlarla (saniyede 50 kez) güncelleniyor,
    // kamera ise her karede (60+ FPS) çiziyor; Rigidbody'de Interpolate kapalıyken Kerem bazı karelerde
    // yerinde sayıp bazılarında sıçrıyor, takip kamerası bunu titreme olarak gösteriyor.
    // Interpolate açılınca Unity iki fizik adımı arasını her kare için yumuşatır. Cinemachine Brain'in
    // varsayılan "Smart Update"i interpolasyonlu Rigidbody'yi doğru takip eder.
    static void TitremeDuzelt()
    {
        var player = GameObject.Find("Player");
        var rb = player != null ? player.GetComponent<Rigidbody2D>() : null;
        if (rb != null && rb.interpolation == RigidbodyInterpolation2D.None)
        {
            Undo.RecordObject(rb, "Interpolate");
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }

    // ---------------- Ders 43 ----------------

    // Hocanın ayarları: Looping kapalı, Duration 0.2 sn, Emission 200/sn (toplam ~40 parçacık),
    // Shape = Sphere (her yöne), Start Lifetime 0.3–1 sn rastgele, Start Speed 3–10 rastgele,
    // Start Color iki renk arası rastgele. Bitiş efekti bitiş çizgisinin, kaza efekti Player'ın çocuğu.
    // Bizim temamız: bitişte fenerin flamalarıyla aynı kırmızı-beyaz konfeti; kazada kar beyazı ile
    // baklava altını arası (kar tozu + baklava kırıntısı). Ek olarak boyut 0.25–0.55 (varsayılan 1 birimlik
    // kareler 3 birimlik Kerem'in yanında çok iri) ve hafif yerçekimi (konfeti/kırıntı süzülerek düşsün).
    // Play On Awake açık bırakıldı (derste de öyle); sonraki derste kodla tetiklenecek. Varsa dokunmaz.
    static void Parcaciklar()
    {
        var fener = GameObject.Find("Bitiş Çizgisi");
        if (fener != null && fener.transform.Find("Bitiş Parçacıkları") == null)
            ParcacikKur("Bitiş Parçacıkları", fener.transform, new Vector3(0f, 1.5f, 0f),
                new Color(0.86f, 0.18f, 0.20f), new Color(0.98f, 0.96f, 0.94f), 0.5f);

        var player = GameObject.Find("Player");
        if (player != null && player.transform.Find("Kaza Parçacıkları") == null)
            ParcacikKur("Kaza Parçacıkları", player.transform, new Vector3(0.3f, 1.0f, 0f),
                new Color(0.97f, 0.97f, 1f), new Color(0.85f, 0.60f, 0.25f), 0.8f);
    }

    static void ParcacikKur(string ad, Transform ebeveyn, Vector3 yerelKonum, Color renk1, Color renk2, float yercekimi)
    {
        var go = new GameObject(ad);
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = yerelKonum;
        go.layer = ebeveyn.gameObject.layer;

        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);   // süreyi değiştirmek için durmuş olmalı

        var main = ps.main;
        main.loop = false;
        main.duration = 0.2f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 1f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 10f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.25f, 0.55f);
        main.startColor = new ParticleSystem.MinMaxGradient(renk1, renk2);
        main.gravityModifier = yercekimi;
        main.playOnAwake = true;

        var emisyon = ps.emission;
        emisyon.rateOverTime = 200f;

        var sekil = ps.shape;
        sekil.shapeType = ParticleSystemShapeType.Sphere;
        sekil.radius = 0.5f;

        // URP'nin varsayılan parçacık materyali (yoksa Unity'nin yerleşik olanı); Kerem'in (10) önünde çizilsin.
        var r = go.GetComponent<ParticleSystemRenderer>();
        var rp = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline;
        Material mat = rp != null ? rp.defaultParticleMaterial : null;
        if (mat == null) mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
        if (mat != null) r.sharedMaterial = mat;
        r.sortingOrder = 15;
    }

    // ---------------- Ders 44 ----------------

    // Hocanın adımları: iki efektte Play On Awake kapalı (oyun başında patlamasın), FinishLine'ın
    // finishParticles ve CrashDetector'ın crashParticles alanlarına efekt objeleri sürüklenir.
    // Hoca Order in Layer'ı 3 yapıyor (pistin önünde); bizimki zaten 15. Sadece boş alanları doldurur.
    static void ParcacikBagla()
    {
        var fener = GameObject.Find("Bitiş Çizgisi");
        var bitisPs = fener != null ? fener.transform.Find("Bitiş Parçacıkları")?.GetComponent<ParticleSystem>() : null;
        var player = GameObject.Find("Player");
        var kazaPs = player != null ? player.transform.Find("Kaza Parçacıkları")?.GetComponent<ParticleSystem>() : null;

        foreach (var ps in new[] { bitisPs, kazaPs })
        {
            if (ps == null) continue;
            var main = ps.main;
            if (main.playOnAwake) { Undo.RecordObject(ps, "Play On Awake"); main.playOnAwake = false; }
        }

        if (fener != null && bitisPs != null) AlanBagla(fener.GetComponent<FinishLine>(), "finishParticles", bitisPs);
        if (player != null && kazaPs != null) AlanBagla(player.GetComponent<CrashDetector>(), "crashParticles", kazaPs);
    }

    static void AlanBagla(Object hedef, string alan, Object deger)
    {
        if (hedef == null || deger == null) return;
        var so = new SerializedObject(hedef);
        var p = so.FindProperty(alan);
        if (p != null && p.objectReferenceValue == null)
        {
            p.objectReferenceValue = deger;
            so.ApplyModifiedProperties();
        }
    }

    // Bizim eklememiz: Kerem yüksekten kara sert inince tepsinin altından iki yana kar sıçrar.
    // "İniş Kar Tozu" Player'ın çocuğu ama dünya uzayında (Kerem kayıp gitse de kar yerinde kalır);
    // tek seferlik 25 tanecik, yukarı yarım daire (Circle, arc 180), pistin kar tonları, hafif yerçekimi.
    // InisKarTozu script'i Player'a eklenir: yere dik çarpma hızı 6'nın üstündeyse oynatır.
    static void InisKarTozuKur()
    {
        var player = GameObject.Find("Player");
        if (player == null) return;

        var t = player.transform.Find("İniş Kar Tozu");
        ParticleSystem ps;
        if (t == null)
        {
            var go = new GameObject("İniş Kar Tozu");
            Undo.RegisterCreatedObjectUndo(go, "İniş Kar Tozu");
            go.transform.SetParent(player.transform, false);
            go.transform.localPosition = new Vector3(0f, -1.45f, 0f);   // tepsinin altı
            go.layer = player.layer;
            ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.loop = false;
            main.duration = 0.3f;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 7f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.2f, 0.45f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.97f, 0.96f, 0.95f), new Color(0.75f, 0.85f, 0.95f));
            main.gravityModifier = 1.2f;

            var emisyon = ps.emission;
            emisyon.rateOverTime = 0f;
            emisyon.SetBursts(new[] { new ParticleSystem.Burst(0f, 25) });

            var sekil = ps.shape;
            sekil.shapeType = ParticleSystemShapeType.Circle;
            sekil.radius = 0.3f;
            sekil.arc = 180f;   // +X'ten başlayıp saat yönünün tersine yarım tur = üst yarım daire

            var r = go.GetComponent<ParticleSystemRenderer>();
            var rp = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline;
            Material mat = rp != null ? rp.defaultParticleMaterial : null;
            if (mat == null) mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
            if (mat != null) r.sharedMaterial = mat;
            r.sortingOrder = 15;
        }
        else ps = t.GetComponent<ParticleSystem>();

        var bilesen = player.GetComponent<InisKarTozu>();
        if (bilesen == null) bilesen = Undo.AddComponent<InisKarTozu>(player);
        AlanBagla(bilesen, "inisParticles", ps);
    }

    // ---------------- Ders 45 ----------------

    // Hoca bulut, ağaç, kaya ve kütükleri elle serpiştirip hepsini boş bir "Environment" objesinin
    // altına topluyor. Bizde: servi, çınar, kardan adam, çöp konteyneri, karlı bank, kar yığını ve
    // 4 çeşit bulut. Yerleşim Python'da pist eğrisine göre hesaplandı ve önizlemesi Muhammed'e gösterildi:
    // zemin süsleri pistin hemen arkasında (Order -1; dipleri karın arkasında kalır), bulutlar en arkada (-10).
    // Boyutu ölçekle değil PPU ile verdik (Kerem 3 birim; servi/çınar ~9, kardan adam ~3.6, konteyner ~2.6).
    // Çarpıştırıcı yok, sadece görüntü. "Çevre" varsa hiç dokunmaz; yerlerini elle oynatabilirsin.
    struct CevreOgesi
    {
        public string yol; public float x, y; public bool ayna; public int sira;
        public CevreOgesi(string yol, float x, float y, bool ayna, int sira) { this.yol = yol; this.x = x; this.y = y; this.ayna = ayna; this.sira = sira; }
    }

    static readonly Dictionary<string, float> CevrePPU = new Dictionary<string, float>
    {
        { "Nesneler/servi", 53f },
        { "Nesneler/cinar", 55f },
        { "Nesneler/kardan_adam", 120f },
        { "Nesneler/cop_konteyneri", 125f },
        { "Nesneler/karli_bank", 135f },
        { "Nesneler/kar_yigini", 125f },
        { "ArkaPlan/bulut_buyuk", 54f },
        { "ArkaPlan/bulut_orta", 54f },
        { "ArkaPlan/bulut_kucuk", 54f },
        { "ArkaPlan/bulut_ince", 54f },
    };

    static readonly CevreOgesi[] CevreYerlesimi =
    {
        new CevreOgesi("Nesneler/cop_konteyneri", -18f, 5.59f, false, -1),
        new CevreOgesi("Nesneler/karli_bank", -11f, 5.26f, false, -1),
        new CevreOgesi("Nesneler/servi", 8f, 6.17f, false, -1),
        new CevreOgesi("Nesneler/kar_yigini", 24f, -2.71f, false, -1),
        new CevreOgesi("Nesneler/kardan_adam", 46f, -5.38f, false, -1),
        new CevreOgesi("Nesneler/servi", 60f, -3.57f, true, -1),
        new CevreOgesi("Nesneler/kar_yigini", 73f, -9.7f, true, -1),
        new CevreOgesi("Nesneler/cinar", 142f, -24.85f, false, -1),
        new CevreOgesi("Nesneler/kardan_adam", 158f, -28.38f, true, -1),
        new CevreOgesi("Nesneler/kar_yigini", 172f, -29.14f, false, -1),
        new CevreOgesi("Nesneler/servi", 200f, -18.2f, false, -1),
        new CevreOgesi("Nesneler/cinar", 218f, -13.93f, true, -1),
        new CevreOgesi("Nesneler/servi", 236f, -15.72f, true, -1),
        new CevreOgesi("Nesneler/kar_yigini", 252f, -24.46f, true, -1),
        new CevreOgesi("Nesneler/kardan_adam", 281f, -37.18f, false, -1),
        new CevreOgesi("Nesneler/cop_konteyneri", 352f, -57.99f, false, -1),
        new CevreOgesi("Nesneler/servi", 392f, -63.63f, false, -1),
        new CevreOgesi("Nesneler/kardan_adam", 419f, -77.3f, true, -1),
        new CevreOgesi("Nesneler/servi", 500f, -93.73f, true, -1),
        new CevreOgesi("Nesneler/karli_bank", 516f, -98.24f, true, -1),
        new CevreOgesi("Nesneler/kardan_adam", 530f, -97.38f, false, -1),
        new CevreOgesi("Nesneler/cinar", 552f, -94.73f, false, -1),
        new CevreOgesi("Nesneler/kar_yigini", 568f, -98.5f, false, -1),
        new CevreOgesi("Nesneler/servi", 584f, -94.7f, true, -1),
        new CevreOgesi("Nesneler/cop_konteyneri", 602f, -97.91f, true, -1),
        new CevreOgesi("ArkaPlan/bulut_buyuk", -5f, 14.98f, false, -10),
        new CevreOgesi("ArkaPlan/bulut_kucuk", 25f, 8.99f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_orta", 55f, 2.19f, false, -10),
        new CevreOgesi("ArkaPlan/bulut_ince", 95f, 2.92f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_buyuk", 130f, -14.89f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_kucuk", 170f, -20.33f, false, -10),
        new CevreOgesi("ArkaPlan/bulut_orta", 205f, -8.44f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_ince", 245f, -11.93f, false, -10),
        new CevreOgesi("ArkaPlan/bulut_buyuk", 280f, -27.01f, false, -10),
        new CevreOgesi("ArkaPlan/bulut_kucuk", 320f, -37.16f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_orta", 355f, -47.41f, false, -10),
        new CevreOgesi("ArkaPlan/bulut_ince", 395f, -59.96f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_buyuk", 430f, -65.13f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_kucuk", 470f, -71.23f, false, -10),
        new CevreOgesi("ArkaPlan/bulut_orta", 505f, -88.23f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_ince", 545f, -87.5f, false, -10),
        new CevreOgesi("ArkaPlan/bulut_buyuk", 585f, -88.5f, true, -10),
        new CevreOgesi("ArkaPlan/bulut_kucuk", 615f, -86.5f, false, -10),
    };

    static void CevreKur()
    {
        foreach (var kv in CevrePPU) SpriteAyarla(ArtYolu + kv.Key + ".png", kv.Value, TextureWrapMode.Clamp);
        if (GameObject.Find("Çevre") != null) return;

        var cevre = new GameObject("Çevre");
        Undo.RegisterCreatedObjectUndo(cevre, "Çevre");
        var zemin = new GameObject("Zemin Süsleri"); zemin.transform.SetParent(cevre.transform, false);
        var bulutlar = new GameObject("Bulutlar"); bulutlar.transform.SetParent(cevre.transform, false);

        foreach (var o in CevreYerlesimi)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtYolu + o.yol + ".png");
            if (sprite == null) continue;
            var go = new GameObject(System.IO.Path.GetFileName(o.yol));
            go.transform.SetParent(o.sira <= -10 ? bulutlar.transform : zemin.transform, false);
            go.transform.position = new Vector3(o.x, o.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.flipX = o.ayna;
            sr.sortingOrder = o.sira;
        }
    }

    // ---------------- Ders 47 ----------------

    // Hocanın ayarları: Circle şekli arc 60 (sadece bir dilim), şekil döndürülüp tahtanın arkasına
    // bakıyor, yarıçap küçük (nokta gibi), Simulation Space = World (tanecikler Kerem'le dönmesin,
    // fırlayıp kendi yollarına gitsin), Duration 3, Play On Awake kapalı, Start Speed 5–15,
    // Start Lifetime 1, Size over Lifetime büyükten sıfıra, Emission 15/sn.
    // Bizde: tepsinin arka ucunda (yerel -0.9, -1.35), şekil 120° döndürülmüş → 120°–180° (geriye ve
    // biraz yukarı), pistin kar tonları, boyut 0.35–0.6 (Kerem 3 birim). SnowTrail script'i Player'da.
    static void KarIziKur()
    {
        var player = GameObject.Find("Player");
        if (player == null) return;

        var t = player.transform.Find("Kar İzi");
        ParticleSystem ps;
        if (t == null)
        {
            var go = new GameObject("Kar İzi");
            Undo.RegisterCreatedObjectUndo(go, "Kar İzi");
            go.transform.SetParent(player.transform, false);
            go.transform.localPosition = new Vector3(-0.9f, -1.35f, 0f);
            go.layer = player.layer;
            ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 3f;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 1f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 15f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.97f, 0.96f, 0.95f), new Color(0.75f, 0.85f, 0.95f));

            var emisyon = ps.emission;
            emisyon.rateOverTime = 15f;

            var sekil = ps.shape;
            sekil.shapeType = ParticleSystemShapeType.Circle;
            sekil.arc = 60f;
            sekil.radius = 0.1f;
            sekil.rotation = new Vector3(0f, 0f, 120f);

            var boy = ps.sizeOverLifetime;
            boy.enabled = true;
            boy.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var r = go.GetComponent<ParticleSystemRenderer>();
            var rp = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline;
            Material mat = rp != null ? rp.defaultParticleMaterial : null;
            if (mat == null) mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
            if (mat != null) r.sharedMaterial = mat;
            r.sortingOrder = 15;
        }
        else ps = t.GetComponent<ParticleSystem>();

        var iz = player.GetComponent<SnowTrail>();
        if (iz == null) iz = Undo.AddComponent<SnowTrail>(player);
        AlanBagla(iz, "snowParticles", ps);
    }

    // ---------------- Ders 50 ----------------

    // Hocanın adımları: Hierarchy → UI → Canvas, içine UI → Text - TextMeshPro ("Score Text"),
    // ilk seferde TMP Essentials import, Canvas Scaler = Scale With Screen Size, referans 1920x1080
    // (oyun penceresi boyut değiştirince yazı küçülüp kaymasın), ScoreManager Canvas'a.
    // Bizde: yazı "Puan: 0", üst ortada, kalın, koyu lacivert (açık mavi gökyüzünde okunsun).
    // Yazı tipi bir sonraki derste (Using Fonts) değişecek.
    // Ders 57'den beri puan Canvas'ının adı "Score Canvas" (hoca da yeniden adlandırıyor).
    // Kapalı (devre dışı) olsa da bulunsun diye sahnenin kök objeleri taranır; GameObject.Find kapalıyı bulmaz.
    const string SkorCanvasAdi = "Score Canvas";

    static GameObject KokBul(string ad)
    {
        foreach (var go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
            if (go.name == ad) return go;
        return null;
    }

    static GameObject SkorCanvasi()
    {
        var go = KokBul(SkorCanvasAdi);
        if (go != null) return go;
        go = KokBul("Canvas");   // ders 50'de "Canvas" diye kurulmuştu → yeni adına geçir
        if (go != null) { Undo.RecordObject(go, "Score Canvas"); go.name = SkorCanvasAdi; }
        return go;
    }

    // Ekranın üstüne çizilen Canvas: Scale With Screen Size, referans 1920x1080 (ders 50).
    static GameObject YeniCanvas(string ad, int sira)
    {
        var canvasGo = new GameObject(ad, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(canvasGo, ad);
        canvasGo.layer = LayerMask.NameToLayer("UI");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = sira;
        var olcek = canvasGo.AddComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1920f, 1080f);
        olcek.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        return canvasGo;
    }

    static void SkorArayuzuKur()
    {
        // TMP temel dosyaları yoksa yazı fontsuz (görünmez) olur: önce import penceresini aç.
        if (AssetDatabase.FindAssets("t:TMP_Settings").Length == 0)
        {
            EditorApplication.ExecuteMenuItem("Window/TextMeshPro/Import TMP Essential Resources");
            Debug.LogWarning("[Tepsi Kayağı] Ders 50: TextMeshPro temel dosyaları yok. Açılan pencerede 'Import TMP Essentials'e bas, bitince Sahneyi Kur'a bir daha bas.");
            return;
        }

        var canvasGo = SkorCanvasi();
        if (canvasGo == null) canvasGo = YeniCanvas(SkorCanvasAdi, 0);

        var t = canvasGo.transform.Find("Score Text");
        TextMeshProUGUI yazi;
        if (t == null)
        {
            var go = new GameObject("Score Text", typeof(RectTransform));
            Undo.RegisterCreatedObjectUndo(go, "Score Text");
            go.transform.SetParent(canvasGo.transform, false);
            go.layer = canvasGo.layer;
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);   // üst orta
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -30f);
            rt.sizeDelta = new Vector2(800f, 110f);
            yazi = go.AddComponent<TextMeshProUGUI>();
            yazi.text = "Puan: 0";
            yazi.fontSize = 72f;
            yazi.fontStyle = FontStyles.Bold;
            yazi.alignment = TextAlignmentOptions.Center;
            yazi.color = new Color(0.13f, 0.18f, 0.32f);
        }
        else yazi = t.GetComponent<TextMeshProUGUI>();

        var sm = canvasGo.GetComponent<ScoreManager>();
        if (sm == null) sm = Undo.AddComponent<ScoreManager>(canvasGo);
        AlanBagla(sm, "scoreText", yazi);
    }

    // ---------------- Ders 51 ----------------

    // Hocanın adımları: internetten lisansı uygun bir font indir → Assets/Fonts → sağ tık
    // Create → TextMeshPro → Font Asset → SDF → Score Text'in Font Asset'ine ver. Vertex Color beyaz,
    // Color Gradient (dikey, iki renk), Atlas malzemesinde Outline kalınlığı ~0.2, Underlay (gölge) açık,
    // ofset aşağı, alfa 200.
    // Bizde: Paytone One (Google Fonts, SIL Open Font License → ticari kullanım serbest, Türkçe
    // harflerin hepsi var: ğ ş ı İ ö ü ç). Baklava altını → kızarmış turuncu gradyan, koyu kahve dış
    // çizgi, yarı saydam gölge. Açık mavi gökyüzünde okunur.
    // Tekrar basılabilir: font varlığı yoksa oluşturur; Score Text'in fontu hâlâ varsayılan
    // (LiberationSans) ise yeni fontu ve renkleri verir, elle değiştirdiysen dokunmaz.
    const string FontKlasoru = "Assets/Fonts";
    const string FontDosyasi = FontKlasoru + "/PaytoneOne-Regular.ttf";

    static void YaziTipiKur()
    {
        var font = AssetDatabase.LoadAssetAtPath<Font>(FontDosyasi);
        if (font == null) { Debug.LogWarning("[Tepsi Kayağı] Ders 51: " + FontDosyasi + " bulunamadı."); return; }

        var fa = FontVarligiBul();
        if (fa == null)
        {
            // Hocanın 2. yolu: Create → TextMeshPro → Font Asset → SDF (en iyi ayarları kendisi seçer)
            Selection.activeObject = font;
            EditorApplication.ExecuteMenuItem("Assets/Create/TextMeshPro/Font Asset/SDF");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            fa = FontVarligiBul();

            // Menü bulunamazsa aynı işi elle yap
            if (fa == null)
            {
                fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA, 1024, 1024);
                string yol = FontKlasoru + "/PaytoneOne-Regular SDF.asset";
                AssetDatabase.CreateAsset(fa, yol);
                fa.material.name = "PaytoneOne-Regular SDF Material";
                AssetDatabase.AddObjectToAsset(fa.material, fa);
                fa.atlasTextures[0].name = "PaytoneOne-Regular SDF Atlas";
                AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
                AssetDatabase.SaveAssets();
            }
            if (fa == null) { Debug.LogWarning("[Tepsi Kayağı] Ders 51: font varlığı oluşturulamadı."); return; }

            // Atlas malzemesi (sadece ilk oluşturmada; sonra elle oynadıklarını ezmez)
            var mat = fa.material;
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.2f);
            mat.SetColor(ShaderUtilities.ID_OutlineColor, new Color(0.36f, 0.12f, 0.08f));   // koyu kahve
            mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            mat.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0.15f, 0.06f, 0.05f, 200f / 255f));
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0.4f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.6f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.2f);
            mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.15f);
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();
        }

        var canvasGo = SkorCanvasi();
        var t = canvasGo != null ? canvasGo.transform.Find("Score Text") : null;
        var yazi = t != null ? t.GetComponent<TextMeshProUGUI>() : null;
        if (yazi == null) return;
        if (yazi.font != null && !yazi.font.name.StartsWith("LiberationSans")) return;   // elle değiştirilmiş

        Undo.RecordObject(yazi, "Yazı tipi");
        yazi.font = fa;
        yazi.fontSharedMaterial = fa.material;
        yazi.fontStyle = FontStyles.Normal;   // font zaten kalın, sahte kalınlık gereksiz
        yazi.color = Color.white;             // hocanın dediği gibi: tepe renk beyaz, rengi gradyan verir
        yazi.enableVertexGradient = true;
        var ust = new Color(1f, 0.86f, 0.35f);    // baklava altını
        var alt = new Color(0.96f, 0.55f, 0.16f); // kızarmış turuncu
        yazi.colorGradient = new VertexGradient(ust, ust, alt, alt);   // dikey: üst iki köşe, alt iki köşe
        EditorUtility.SetDirty(yazi);
    }

    static TMP_FontAsset FontVarligiBul()
    {
        foreach (var guid in AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { FontKlasoru }))
        {
            var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
            if (fa != null && fa.name.StartsWith("PaytoneOne")) return fa;
        }
        return null;
    }

    // ---------------- Ders 52 ----------------

    // Hocanın meydan okuması: Assets/PowerUps klasöründe üç PowerUp dosyası.
    // Short Speed (speed, 10, 2 sn), Long Speed (speed, 10, 10 sn), Short Torque (torque, 10, 2 sn).
    // Sadece eksik dosyayı oluşturur; var olanın değerlerine (elle değiştirdiysen) dokunmaz.
    const string GuclendirmeKlasoru = "Assets/PowerUps";

    static void GuclendirmeVerileri()
    {
        if (!AssetDatabase.IsValidFolder(GuclendirmeKlasoru))
            AssetDatabase.CreateFolder("Assets", "PowerUps");

        GuclendirmeOlustur("Short Speed", "speed", 10f, 2f);
        GuclendirmeOlustur("Long Speed", "speed", 10f, 10f);
        GuclendirmeOlustur("Short Torque", "torque", 10f, 2f);
        AssetDatabase.SaveAssets();
    }

    static void GuclendirmeOlustur(string ad, string tur, float deger, float sure)
    {
        string yol = GuclendirmeKlasoru + "/" + ad + ".asset";
        if (AssetDatabase.LoadAssetAtPath<PowerUpSO>(yol) != null) return;

        var so = ScriptableObject.CreateInstance<PowerUpSO>();
        AssetDatabase.CreateAsset(so, yol);
        // Alanlar private [SerializeField]; editörden SerializedObject ile doldurulur
        var s = new SerializedObject(so);
        s.FindProperty("powerUpType").stringValue = tur;
        s.FindProperty("valueChange").floatValue = deger;
        s.FindProperty("time").floatValue = sure;
        s.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(so);
    }

    // ---------------- Ders 53 ----------------

    // Hocada: hediye çantası sprite'ı sahneye, Box Collider 2D (Is Trigger), PowerUpManager, alanına
    // önce Short Speed, meydan okumadan sonra Short Torque.
    // Bizde iki nesne, projede zaten olan çizimlerle (diğer süslerle aynı stil):
    // "Power Up - Salep" (Short Speed, ilk geniş tümsekte; kışın sıcak salep, Kerem'i hızlandırır) ve
    // "Power Up - Simit" (Short Torque, 2. rampadan hemen önce: dönme gücüyle atlayışta takla kolaylaşsın).
    // Pistin 1 birim üstünde, küçük (~1.3 birim): Kerem'in tepsisi değer, kafa tetikleyicisi değmez
    // (ikisi de değseydi OnTriggerEnter2D iki kez çalışıp güçlendirme iki kat olurdu).
    // Konumları sadece ilk kurulumda ayarlanır; sonra elle taşıyabilirsin, ezilmez.
    const string GucYolu = "Assets/Art/Nesneler/";

    static void GuclendirmeNesneleri()
    {
        SpriteAyarla(GucYolu + "salep.png", 200f, TextureWrapMode.Clamp);   // ~0.8 x 1.65 birim
        SpriteAyarla(GucYolu + "simit.png", 190f, TextureWrapMode.Clamp);   // ~1.3 birim
        GucNesnesi("Power Up - Salep", "salep.png", "Short Speed", 55f);
        GucNesnesi("Power Up - Simit", "simit.png", "Short Torque", 280f);
    }

    static void GucNesnesi(string ad, string resim, string veri, float x)
    {
        var go = GameObject.Find(ad);
        if (go == null)
        {
            go = new GameObject(ad);
            Undo.RegisterCreatedObjectUndo(go, ad);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(GucYolu + resim);
            sr.sortingOrder = 5;   // pistin önünde, Kerem'in (10) arkasında
            var kutu = go.AddComponent<BoxCollider2D>();   // boyutu sprite'tan
            kutu.isTrigger = true;   // Kerem içinden geçsin
            go.transform.position = new Vector3(x, PistYuzeyiY(x) + 1.0f, 0f);
        }
        var pm = go.GetComponent<PowerUpManager>();
        if (pm == null) pm = Undo.AddComponent<PowerUpManager>(go);
        AlanBagla(pm, "powerUp", AssetDatabase.LoadAssetAtPath<PowerUpSO>(GuclendirmeKlasoru + "/" + veri + ".asset"));
    }

    // x'te pistin üst yüzeyi: yukarıdan aşağı ışın, Floor katmanına çarptığı yer.
    static float PistYuzeyiY(float x)
    {
        Physics2D.SyncTransforms();
        var hit = Physics2D.Raycast(new Vector2(x, 300f), Vector2.down, 1000f, LayerMask.GetMask("Floor"));
        return hit.collider != null ? hit.point.y : 0f;
    }

    // ---------------- Ders 55 ----------------

    // Hoca: Kar İzi'ni Ctrl+D ile çoğaltıp oyuncunun ortasına koyuyor; renk iki ton arası rastgele
    // (önce yeşil, gökyüzünde görünmeyince turuncu-kırmızı ateş), Shape arc 60 → 180 ve dönüş 0,
    // Emission 30/sn, Start Lifetime 1 → 1.5, Start Speed 15 → 25, Play On Awake kapalı,
    // ad "Power Up Particles". PlayerController.powerUpParticles alanına bağlanıyor.
    // Bizde: sıcak salep/simit fırını rengi: altın sarısı ↔ kızıl turuncu; Kerem'in arkasında
    // (Order 9, Kerem 10) ki kıvılcımlar onun içinden değil arkasından çıksın.
    static void GuclendirmeParcaciklari()
    {
        var player = GameObject.Find("Player");
        if (player == null) return;

        var t = player.transform.Find("Power Up Particles");
        ParticleSystem ps;
        if (t == null)
        {
            var go = new GameObject("Power Up Particles");
            Undo.RegisterCreatedObjectUndo(go, "Power Up Particles");
            go.transform.SetParent(player.transform, false);
            go.transform.localPosition = new Vector3(0f, -0.3f, 0f);   // Kerem'in ortası
            go.layer = player.layer;
            ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.duration = 3f;
            main.loop = true;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = 1.5f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(5f, 25f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.55f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.82f, 0.25f), new Color(0.93f, 0.33f, 0.12f));

            var emisyon = ps.emission;
            emisyon.rateOverTime = 30f;

            var sekil = ps.shape;
            sekil.shapeType = ParticleSystemShapeType.Circle;
            sekil.arc = 180f;                 // üst yarım daire
            sekil.radius = 0.1f;
            sekil.rotation = Vector3.zero;

            var boy = ps.sizeOverLifetime;
            boy.enabled = true;
            boy.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            var r = go.GetComponent<ParticleSystemRenderer>();
            var rp = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline;
            Material mat = rp != null ? rp.defaultParticleMaterial : null;
            if (mat == null) mat = AssetDatabase.GetBuiltinExtraResource<Material>("Default-ParticleSystem.mat");
            if (mat != null) r.sharedMaterial = mat;
            r.sortingOrder = 9;   // Kerem'in (10) arkasında
        }
        else ps = t.GetComponent<ParticleSystem>();

        AlanBagla(player.GetComponent<PlayerController>(), "powerUpParticles", ps);
    }

    // ---------------- Ders 57 ----------------

    // Hoca: Canvas'ı kopyalayıp "Score Canvas" / "Select Canvas" yapıyor; Select Canvas'ta
    // "Layout Group" (Horizontal Layout Group, Child Alignment = Middle Center), içinde her karakter
    // için bir TextMeshPro düğmesi (büyük; içinde karakter resmi + altta adı, siyah kalın), üstte
    // "Choose Your Character" yazısı (üst ortaya sabit, fontu oyunun fontu, 72+).
    // Bizde: "Kerem" ve "Muhtar Bey" (projede hazır çizim, bakır tepsili), başlık "Karakterini Seç".
    // Resimlerde genişlik/yükseklik/ölçek ile uğraşmak yerine Image → Preserve Aspect açık:
    // resim kutuya sığar, ezilmez. Düğmelerin çalışması bir sonraki derste (OnClick).
    // Butonlar fareyle tıklansın diye sahnede bir EventSystem olmalı (UI menüsünden Canvas
    // eklerken Unity kendisi ekler; kodla kurduğumuz için biz ekliyoruz, Input System modülüyle).
    const string SecimCanvasAdi = "Select Canvas";

    static void KarakterSecimMenusu()
    {
        SpriteAyarla(KarakterYolu + "muhtar_bey.png", 270f, TextureWrapMode.Clamp);
        OlaySistemi();

        var varOlan = KokBul(SecimCanvasAdi);
        if (varOlan != null)
        {
            // Düzeltme: düğmeler hâlâ Unity'nin varsayılan renklerindeyse bizim renkleri ver
            foreach (var b in varOlan.GetComponentsInChildren<Button>(true))
                if (b.colors == ColorBlock.defaultColorBlock) { Undo.RecordObject(b, "Düğme renkleri"); b.colors = DugmeRenkleri(); }
            return;   // bir kez kurulur; sonra elle düzenlersin
        }
        var fa = FontVarligiBul();

        var canvasGo = YeniCanvas(SecimCanvasAdi, 1);   // puanın üstünde

        // Başlık: üst ortaya sabit (çapa + pivot üst orta, ders 56)
        var baslik = YeniUI("Title Text", canvasGo.transform);
        var brt = (RectTransform)baslik.transform;
        brt.anchorMin = brt.anchorMax = brt.pivot = new Vector2(0.5f, 1f);
        brt.anchoredPosition = new Vector2(0f, -60f);
        brt.sizeDelta = new Vector2(1400f, 150f);
        var bt = baslik.AddComponent<TextMeshProUGUI>();
        bt.text = "Karakterini Seç";
        bt.fontSize = 110f;
        bt.alignment = TextAlignmentOptions.Center;
        if (fa != null) { bt.font = fa; bt.fontSharedMaterial = fa.material; }
        bt.enableVertexGradient = true;
        var ust = new Color(1f, 0.86f, 0.35f);
        var alt = new Color(0.96f, 0.55f, 0.16f);
        bt.colorGradient = new VertexGradient(ust, ust, alt, alt);

        // Düzen grubu: düğmeleri yan yana ortalar, aralığı kendisi ayarlar
        var duzen = YeniUI("Layout Group", canvasGo.transform);
        var drt = (RectTransform)duzen.transform;
        drt.anchorMin = drt.anchorMax = drt.pivot = new Vector2(0.5f, 0.5f);
        drt.anchoredPosition = new Vector2(0f, -40f);
        drt.sizeDelta = new Vector2(1200f, 560f);
        var yatay = duzen.AddComponent<HorizontalLayoutGroup>();
        yatay.childAlignment = TextAnchor.MiddleCenter;
        yatay.spacing = 80f;
        yatay.childControlWidth = yatay.childControlHeight = false;
        yatay.childForceExpandWidth = yatay.childForceExpandHeight = false;

        KarakterDugmesi("Kerem Button", "Kerem", "kerem.png", duzen.transform, fa);
        KarakterDugmesi("Muhtar Button", "Muhtar Bey", "muhtar_bey.png", duzen.transform, fa);
    }

    // Düzeltme (Muhammed: "üstüne gelince siyahlaşıyor"): Unity'nin varsayılanı üstüne gelince
    // ve basınca rengi koyulaştırıyor; krem düğmede gri-siyah görünüyordu. Renk Image rengiyle
    // ÇARPILIR, yani beyaz = değişmez, koyu = karartır. Biz: normal beyaz (krem kalır), üstüne
    // gelince/seçiliyken altın sarısı parlama, basınca biraz daha sıcak turuncu.
    static ColorBlock DugmeRenkleri()
    {
        var c = ColorBlock.defaultColorBlock;
        c.normalColor = Color.white;
        c.highlightedColor = new Color(1f, 0.9f, 0.55f);
        c.selectedColor = new Color(1f, 0.9f, 0.55f);
        c.pressedColor = new Color(1f, 0.75f, 0.4f);
        c.fadeDuration = 0.08f;
        return c;
    }

    static GameObject YeniUI(string ad, Transform ebeveyn)
    {
        var go = new GameObject(ad, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.transform.SetParent(ebeveyn, false);
        go.layer = LayerMask.NameToLayer("UI");
        return go;
    }

    static void KarakterDugmesi(string ad, string isim, string resim, Transform ebeveyn, TMP_FontAsset fa)
    {
        var dugme = YeniUI(ad, ebeveyn);
        ((RectTransform)dugme.transform).sizeDelta = new Vector2(460f, 520f);
        var arka = dugme.AddComponent<Image>();
        arka.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");   // yuvarlak köşe
        arka.type = Image.Type.Sliced;
        arka.color = new Color(1f, 0.97f, 0.9f);   // kar beyazı / krem
        var btn = dugme.AddComponent<Button>();
        btn.colors = DugmeRenkleri();

        // Karakter resmi: düğmenin çocuğu; çapası ebeveyne (düğmeye) göre çalışır
        var res = YeniUI("Image", dugme.transform);
        var rrt = (RectTransform)res.transform;
        rrt.anchorMin = rrt.anchorMax = rrt.pivot = new Vector2(0.5f, 0.5f);
        rrt.anchoredPosition = new Vector2(0f, 40f);
        rrt.sizeDelta = new Vector2(400f, 400f);
        var img = res.AddComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(KarakterYolu + resim);
        img.preserveAspect = true;    // ezilmesin
        img.raycastTarget = false;    // tıklamayı düğme alsın

        // Adı: düğmenin altına sabit
        var yazi = YeniUI("Text (TMP)", dugme.transform);
        var yrt = (RectTransform)yazi.transform;
        yrt.anchorMin = yrt.anchorMax = yrt.pivot = new Vector2(0.5f, 0f);
        yrt.anchoredPosition = new Vector2(0f, 18f);
        yrt.sizeDelta = new Vector2(440f, 80f);
        var t = yazi.AddComponent<TextMeshProUGUI>();
        t.text = isim;
        t.fontSize = 60f;
        t.alignment = TextAlignmentOptions.Center;
        t.color = new Color(0.12f, 0.1f, 0.1f);   // siyaha yakın (hoca: siyah, kalın)
        t.raycastTarget = false;
        if (fa != null) { t.font = fa; t.fontSharedMaterial = fa.material; }
        else t.fontStyle = FontStyles.Bold;
    }

    static void OlaySistemi()
    {
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include) != null) return;
        var go = new GameObject("EventSystem");
        Undo.RegisterCreatedObjectUndo(go, "EventSystem");
        go.AddComponent<UnityEngine.EventSystems.EventSystem>();
        go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();   // yeni Input System
    }

    // ---------------- Ders 58 ----------------

    // Hoca: Select Canvas'a CharSelectManager (kopyadan kalan ScoreManager silinir), Score Canvas
    // başta kapalı, Player'da "Dino Sprite" kopyalanıp "Frog Sprite" yapılır (çarpıştırıcılarla hizalanır),
    // iki görsel de başta kapalı; her düğmenin On Click listesine Select Canvas + ChooseX metodu.
    // PlayerController'da scoreManager artık SerializeField (kapalı Canvas Find ile bulunamıyor).
    // Bizde: "Muhtar Sprite" (muhtar_bey.png, 270 PPU). Tepsisi Kerem'inkiyle aynı yere gelsin diye
    // yerel konum (-0.08, 0.07): resimlerin tepsi alt kenarı ve ortası pikselden ölçüldü. Kafa
    // tetikleyicisi (0.3, 1.0) iki yüze de oturuyor, değiştirmedik.
    // Kurulum sadece ilk seferde: Muhtar Sprite yoksa oluşturur ve iki görseli kapatır; CharSelectManager
    // yoksa ekler ve Score Canvas'ı kapatır; düğmenin On Click'i boşsa bağlar. Alanlar boşsa doldurulur.
    static void KarakterSecimiBagla()
    {
        var player = GameObject.Find("Player");
        var secim = KokBul(SecimCanvasAdi);
        var skor = SkorCanvasi();
        if (player == null || secim == null || skor == null) return;

        var kerem = player.transform.Find("Kerem Sprite");
        var muhtar = player.transform.Find("Muhtar Sprite");
        if (muhtar == null && kerem != null)
        {
            var go = new GameObject("Muhtar Sprite");
            Undo.RegisterCreatedObjectUndo(go, "Muhtar Sprite");
            go.transform.SetParent(player.transform, false);
            go.transform.localPosition = kerem.localPosition + new Vector3(-0.08f, 0.07f, 0f);
            go.layer = kerem.gameObject.layer;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(KarakterYolu + "muhtar_bey.png");
            sr.sortingOrder = 10;
            muhtar = go.transform;
            // Hocadaki gibi ikisi de başta kapalı; hangisi seçilirse o açılır
            Undo.RecordObject(kerem.gameObject, "Görsel kapalı");
            kerem.gameObject.SetActive(false);
            go.SetActive(false);
        }

        // Kopyadan kalan ScoreManager varsa sil (bizde Select Canvas kopya değil, ama tedbir)
        var fazla = secim.GetComponent<ScoreManager>();
        if (fazla != null) Undo.DestroyObjectImmediate(fazla);

        var csm = secim.GetComponent<CharSelectManager>();
        if (csm == null)
        {
            csm = Undo.AddComponent<CharSelectManager>(secim);
            Undo.RecordObject(skor, "Score Canvas kapalı");
            skor.SetActive(false);   // seçim yapılınca BeginGame açar
        }
        AlanBagla(csm, "scoreCanvas", skor);
        if (kerem != null) AlanBagla(csm, "keremSprite", kerem.gameObject);
        if (muhtar != null) AlanBagla(csm, "muhtarSprite", muhtar.gameObject);

        // Düğmelerin On Click'i (Inspector'daki + ile eklenen kalıcı olay)
        DugmeyeBagla(secim, "Kerem Button", new UnityEngine.Events.UnityAction(csm.ChooseKerem));
        DugmeyeBagla(secim, "Muhtar Button", new UnityEngine.Events.UnityAction(csm.ChooseMuhtar));

        // PlayerController.scoreManager (kapalı Canvas'taki ScoreManager)
        AlanBagla(player.GetComponent<PlayerController>(), "scoreManager", skor.GetComponent<ScoreManager>());
    }

    static void DugmeyeBagla(GameObject kok, string ad, UnityEngine.Events.UnityAction metot)
    {
        foreach (var b in kok.GetComponentsInChildren<Button>(true))
        {
            if (b.name != ad || b.onClick.GetPersistentEventCount() > 0) continue;
            Undo.RecordObject(b, "On Click");
            UnityEditor.Events.UnityEventTools.AddPersistentListener(b.onClick, metot);
            EditorUtility.SetDirty(b);
        }
    }

    // ---------------- Bizim ek 1: Katmanlı arka plan ----------------

    // Muhammed'in isteği (Snow Surfer bitince "buna özel şeyler"): projede hazır arka plan çizimleri.
    // uzak.png = İstanbul silüeti + Boğaz, orta.png = karlı mahalle evleri, yakin.png = taş duvar + çit,
    // gunes.png. Hepsi yatayda kesintisiz tekrarlanabilir. ArkaPlanKaydirma script'i her katmanı
    // kameraya göre konumlar (dikey kilitli, yatay parallax, sonsuz tekrar).
    // Boy/konum ilk tahmin; Play'de Inspector'dan Ekran Konumu ile oynayıp elle ayarla. Bu adım sadece
    // "Arka Plan" yoksa kurar, sonra elle yaptıklarına dokunmaz.
    // Sıralama: güneş -40, silüet -30, evler -25, duvar -20 (bulutlar -10 önlerinde, pist 0).
    const string ArkaPlanYolu = ArtYolu + "ArkaPlan/";

    static void ArkaPlanKur()
    {
        // Yükseklik (birim) → PPU: resim yüksekliği / istenen boy
        ArkaPlanResmi("uzak.png", 275f / 8f);    // 8 birim boy
        ArkaPlanResmi("orta.png", 318f / 6.5f);  // 6.5 birim
        ArkaPlanResmi("yakin.png", 199f / 4f);   // 4 birim
        ArkaPlanResmi("gunes.png", 264f / 3.2f); // 3.2 birim
        ArkaPlanResmi("beyaz.png", 8f);          // 1 birimlik beyaz kare (sis perdesi için)

        var varOlan = KokBul("Arka Plan");
        if (varOlan != null) { SisPerdesi(varOlan); return; }
        var kok = new GameObject("Arka Plan");
        Undo.RegisterCreatedObjectUndo(kok, "Arka Plan");

        //            ad                 resim         oran   ekran konumu (orta)        sıra  tekrar
        ArkaPlanKatmani(kok, "Güneş", "gunes.png", 1f, new Vector2(12f, 6.5f), -40, false);
        ArkaPlanKatmani(kok, "Uzak - Silüet", "uzak.png", 0.92f, new Vector2(0f, 2f), -30, true);
        ArkaPlanKatmani(kok, "Orta - Evler", "orta.png", 0.8f, new Vector2(0f, -4.5f), -25, true);
        ArkaPlanKatmani(kok, "Yakın - Duvar", "yakin.png", 0.6f, new Vector2(0f, -8f), -20, true);
        SisPerdesi(kok);
    }

    // Düzeltme (level-tasarimi skill'iyle bakış): mahalle evleri pist ve Kerem kadar doygun ve
    // kontrastlıydı, oyuncunun baktığı yerde (sağda, iniş yönünde) onlarla yarışıyordu.
    // Kural: arka plan oyun alanından daha az kontrastlı olsun, ön-orta-arka katmanlar atmosferle ayrılsın.
    // Çözüm: güneş/silüet/evlerin önüne, duvarın ve pistin arkasına yarı saydam gökyüzü renginde bir
    // perde (Order -22). Arka plan biraz soluklaşır (uzaklık sisi), pist ve Kerem öne çıkar.
    // Kameraya kilitli, ekranı kaplar. Saydamlığı Inspector'dan Color → A ile ayarla (0 = kapalı).
    static void SisPerdesi(GameObject kok)
    {
        if (kok.transform.Find("Sis Perdesi") != null) return;
        var go = new GameObject("Sis Perdesi");
        Undo.RegisterCreatedObjectUndo(go, "Sis Perdesi");
        go.transform.SetParent(kok.transform, false);
        go.transform.localScale = new Vector3(90f, 40f, 1f);   // 21:9 ekranı da kaplar
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArkaPlanYolu + "beyaz.png");
        sr.color = new Color(Gokyuzu.r, Gokyuzu.g, Gokyuzu.b, 0.35f);
        sr.sortingOrder = -22;   // evler (-25) önünde, duvar (-20) arkasında
        var ak = go.AddComponent<ArkaPlanKaydirma>();
        var s = new SerializedObject(ak);
        s.FindProperty("kaydirmaOrani").floatValue = 1f;
        s.FindProperty("ekranKonumu").vector2Value = Vector2.zero;
        s.FindProperty("tekrarla").boolValue = false;
        s.ApplyModifiedPropertiesWithoutUndo();
    }

    // Tiled çizim için: Single sprite, Full Rect mesh, Repeat sarma, mipmap kapalı.
    static void ArkaPlanResmi(string dosya, float ppu)
    {
        var imp = AssetImporter.GetAtPath(ArkaPlanYolu + dosya) as TextureImporter;
        if (imp == null) { Debug.LogWarning("[Tepsi Kayağı] Görsel yok: " + dosya); return; }
        bool degisti = false;
        if (imp.textureType != TextureImporterType.Sprite) { imp.textureType = TextureImporterType.Sprite; degisti = true; }
        if (imp.spriteImportMode != SpriteImportMode.Single) { imp.spriteImportMode = SpriteImportMode.Single; degisti = true; }
        if (Mathf.Approximately(imp.spritePixelsPerUnit, 100f)) { imp.spritePixelsPerUnit = ppu; degisti = true; }   // elle değiştirdiysen ezme
        if (imp.wrapMode != TextureWrapMode.Repeat) { imp.wrapMode = TextureWrapMode.Repeat; degisti = true; }
        if (imp.mipmapEnabled) { imp.mipmapEnabled = false; degisti = true; }
        var ayar = new TextureImporterSettings();
        imp.ReadTextureSettings(ayar);
        if (ayar.spriteMeshType != SpriteMeshType.FullRect) { ayar.spriteMeshType = SpriteMeshType.FullRect; imp.SetTextureSettings(ayar); degisti = true; }
        if (degisti) imp.SaveAndReimport();
    }

    static void ArkaPlanKatmani(GameObject kok, string ad, string dosya, float oran, Vector2 konum, int sira, bool tekrar)
    {
        var go = new GameObject(ad);
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.transform.SetParent(kok.transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArkaPlanYolu + dosya);
        sr.sortingOrder = sira;
        if (tekrar && sr.sprite != null)
        {
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.tileMode = SpriteTileMode.Continuous;
            // 5 resim genişliği: en geniş ekranda (21:9) bile kenar görünmez
            sr.size = new Vector2(sr.sprite.bounds.size.x * 5f, sr.sprite.bounds.size.y);
        }
        var ak = go.AddComponent<ArkaPlanKaydirma>();
        var s = new SerializedObject(ak);
        s.FindProperty("kaydirmaOrani").floatValue = oran;
        s.FindProperty("ekranKonumu").vector2Value = konum;
        s.FindProperty("tekrarla").boolValue = tekrar;
        s.ApplyModifiedPropertiesWithoutUndo();
        var cam = Camera.main;
        if (cam != null) go.transform.position = new Vector3(cam.transform.position.x + konum.x, cam.transform.position.y + konum.y, 0f);
    }

    // ---------------- Bizim ek 2: Karakter değerleri ----------------

    // Kerem: çevik. Muhtar Bey: hızlı kayar, havada sabit, yavaş döner; takla zor olduğu için 150 puan.
    // Dönme hızı kabaca tork / sönümleme: Kerem 11/15 ≈ 0.73, Muhtar 8/18 ≈ 0.44 (≈ %60'ı).
    // Muhtar biraz daha ağır (yerçekimi 1.0) → havada daha az kalır. Sayılar ilk tahmin;
    // Assets/Karakterler'deki dosyalardan Play'de değiştirip dene (ScriptableObject Play'den çıkınca
    // da değişik kalır, dikkat).
    const string KarakterVeriKlasoru = "Assets/Karakterler";

    static void KarakterDegerleri()
    {
        if (!AssetDatabase.IsValidFolder(KarakterVeriKlasoru)) AssetDatabase.CreateFolder("Assets", "Karakterler");
        var kerem = KarakterVerisi("Kerem", 11f, 15f, 15f, 20f, 0.9f, 100);
        var muhtar = KarakterVerisi("Muhtar Bey", 8f, 18f, 17f, 22f, 1.0f, 150);
        AssetDatabase.SaveAssets();

        var secim = KokBul(SecimCanvasAdi);
        if (secim == null) return;
        var csm = secim.GetComponent<CharSelectManager>();
        AlanBagla(csm, "keremData", kerem);
        AlanBagla(csm, "muhtarData", muhtar);

        // Oyuncu farkı görmeden seçemez: düğmelere kısa açıklama
        DugmeAciklamasi(secim, "Kerem Button", "Çevik · hızlı döner");
        DugmeAciklamasi(secim, "Muhtar Button", "Hızlı kayar · takla 150");
        SecimMenusuDuzelt(secim);
    }

    // Hızlı UI düzeltmesi (büyük UI elden geçirmesi en sonda):
    // 1) Açıklama tek satıra sığmayınca isim üstüne biniyordu → metin kısaldı, tek satır, sığmazsa yazı küçülür.
    // 2) Menü oyunun kalabalık görüntüsünün üstünde düğmeler ayrışmıyordu → arkaya yarı saydam koyu perde.
    static void SecimMenusuDuzelt(GameObject secim)
    {
        foreach (var t in secim.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (t.name != "Açıklama") continue;
            Undo.RecordObject(t, "Açıklama");
            if (t.text == "Hızlı kayar · takla 150 puan") t.text = "Hızlı kayar · takla 150";
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.enableAutoSizing = true;
            t.fontSizeMin = 22f;
            t.fontSizeMax = 32f;
        }

        if (secim.transform.Find("Karartma") == null)
        {
            var go = YeniUI("Karartma", secim.transform);
            go.transform.SetAsFirstSibling();   // en arkada (UI'de hiyerarşide üstteki önce çizilir)
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;        // ekranın tamamına yayıl (stretch)
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var img = go.AddComponent<Image>();
            img.color = new Color(0.08f, 0.1f, 0.18f, 0.45f);   // koyu lacivert, yarı saydam
            img.raycastTarget = false;
        }
    }

    static CharacterSO KarakterVerisi(string ad, float tork, float sonum, float hiz, float boost, float yercekimi, int puan)
    {
        string yol = KarakterVeriKlasoru + "/" + ad + ".asset";
        var var_ = AssetDatabase.LoadAssetAtPath<CharacterSO>(yol);
        if (var_ != null) return var_;   // elle değiştirdiysen dokunma
        var so = ScriptableObject.CreateInstance<CharacterSO>();
        AssetDatabase.CreateAsset(so, yol);
        var s = new SerializedObject(so);
        s.FindProperty("torqueAmount").floatValue = tork;
        s.FindProperty("angularDamping").floatValue = sonum;
        s.FindProperty("baseSpeed").floatValue = hiz;
        s.FindProperty("boostSpeed").floatValue = boost;
        s.FindProperty("gravityScale").floatValue = yercekimi;
        s.FindProperty("flipScore").intValue = puan;
        s.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(so);
        return so;
    }

    // Düğmeye ad altında küçük açıklama ekler. Yer açmak için düğme hâlâ ilk kurulumdaki boyuttaysa
    // (460x520) biraz uzatır, resmi ve adı yukarı alır; elle değiştirdiysen boyutlara dokunmaz.
    static void DugmeAciklamasi(GameObject kok, string dugmeAdi, string metin)
    {
        foreach (var b in kok.GetComponentsInChildren<Button>(true))
        {
            if (b.name != dugmeAdi || b.transform.Find("Açıklama") != null) continue;
            var rt = (RectTransform)b.transform;
            if (rt.sizeDelta == new Vector2(460f, 520f))
            {
                Undo.RecordObject(rt, "Düğme boyu");
                rt.sizeDelta = new Vector2(460f, 590f);
                var res = b.transform.Find("Image") as RectTransform;
                if (res != null) { Undo.RecordObject(res, "Resim"); res.anchoredPosition = new Vector2(0f, 75f); }
                var ad = b.transform.Find("Text (TMP)") as RectTransform;
                if (ad != null) { Undo.RecordObject(ad, "Ad"); ad.anchoredPosition = new Vector2(0f, 70f); }
            }
            var go = YeniUI("Açıklama", b.transform);
            var art = (RectTransform)go.transform;
            art.anchorMin = art.anchorMax = art.pivot = new Vector2(0.5f, 0f);
            art.anchoredPosition = new Vector2(0f, 22f);
            art.sizeDelta = new Vector2(440f, 50f);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text = metin;
            t.fontSize = 32f;
            t.alignment = TextAlignmentOptions.Center;
            t.color = new Color(0.45f, 0.25f, 0.12f);   // kahve
            t.raycastTarget = false;
            var fa = FontVarligiBul();
            if (fa != null) { t.font = fa; t.fontSharedMaterial = DuzFontMalzemesi(fa); }
        }
    }

    // Küçük yazılar için dış çizgisiz, gölgesiz kopya malzeme (puan yazısının malzemesi küçükte ağır duruyor)
    static Material DuzFontMalzemesi(TMP_FontAsset fa)
    {
        string yol = FontKlasoru + "/PaytoneOne Duz.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m != null) return m;
        m = new Material(fa.material);
        m.SetFloat(ShaderUtilities.ID_OutlineWidth, 0f);
        m.DisableKeyword(ShaderUtilities.Keyword_Underlay);
        AssetDatabase.CreateAsset(m, yol);
        return m;
    }

    // ---------------- Bizim ek 3: Sonuç ekranı ----------------

    // "Result Canvas" (açık, sıra 2) + SonucEkrani; içinde "Panel" (başta kapalı): ekranı kaplayan
    // karartma + ortada krem kart: başlık, puan, en iyi, "Yeni rekor!", iki düğme (Tekrar Oyna /
    // Karakter Değiştir). Bir kez kurulur; sonra elle düzenlediklerin ezilmez. Alanlar ve OnClick boşsa bağlanır.
    static void SonucEkraniKur()
    {
        var kok = KokBul("Result Canvas");
        if (kok == null)
        {
            var fa = FontVarligiBul();
            var duz = fa != null ? DuzFontMalzemesi(fa) : null;
            kok = YeniCanvas("Result Canvas", 2);

            var panel = YeniUI("Panel", kok.transform);
            var prt = (RectTransform)panel.transform;
            prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one;
            prt.offsetMin = prt.offsetMax = Vector2.zero;
            var karartma = panel.AddComponent<Image>();
            karartma.color = new Color(0.08f, 0.1f, 0.18f, 0.55f);

            var kart = YeniUI("Kart", panel.transform);
            var krt = (RectTransform)kart.transform;
            krt.anchorMin = krt.anchorMax = krt.pivot = new Vector2(0.5f, 0.5f);
            krt.sizeDelta = new Vector2(940f, 640f);
            var kartImg = kart.AddComponent<Image>();
            kartImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            kartImg.type = Image.Type.Sliced;
            kartImg.color = new Color(1f, 0.97f, 0.9f);

            var baslik = KartYazisi(kart.transform, "Başlık", "İskeleye vardın!", new Vector2(0f, 210f), new Vector2(880f, 140f), 92f, fa, null);
            baslik.enableVertexGradient = true;
            var ust = new Color(1f, 0.86f, 0.35f); var alt = new Color(0.96f, 0.55f, 0.16f);
            baslik.colorGradient = new VertexGradient(ust, ust, alt, alt);
            var puan = KartYazisi(kart.transform, "Puan Yazısı", "Puan: 0", new Vector2(0f, 80f), new Vector2(880f, 80f), 60f, fa, duz);
            puan.color = new Color(0.15f, 0.12f, 0.12f);
            var enIyi = KartYazisi(kart.transform, "En İyi Yazısı", "En iyi: 0", new Vector2(0f, 0f), new Vector2(880f, 64f), 44f, fa, duz);
            enIyi.color = new Color(0.45f, 0.25f, 0.12f);
            var rekor = KartYazisi(kart.transform, "Rekor Yazısı", "Yeni rekor!", new Vector2(0f, -70f), new Vector2(880f, 70f), 52f, fa, null);
            rekor.color = new Color(0.9f, 0.3f, 0.15f);
            rekor.gameObject.SetActive(false);

            var dugmeler = YeniUI("Düğmeler", kart.transform);
            var drt = (RectTransform)dugmeler.transform;
            drt.anchorMin = drt.anchorMax = drt.pivot = new Vector2(0.5f, 0.5f);
            drt.anchoredPosition = new Vector2(0f, -205f);
            drt.sizeDelta = new Vector2(880f, 130f);
            var yatay = dugmeler.AddComponent<HorizontalLayoutGroup>();
            yatay.childAlignment = TextAnchor.MiddleCenter;
            yatay.spacing = 40f;
            yatay.childControlWidth = yatay.childControlHeight = false;
            yatay.childForceExpandWidth = yatay.childForceExpandHeight = false;
            SonucDugmesi(dugmeler.transform, "Tekrar Oyna Button", "Tekrar Oyna", fa, duz);
            SonucDugmesi(dugmeler.transform, "Karakter Değiştir Button", "Karakter Değiştir", fa, duz);

            var se = kok.AddComponent<SonucEkrani>();
            AlanBagla(se, "panel", panel);
            AlanBagla(se, "baslikYazisi", baslik);
            AlanBagla(se, "puanYazisi", puan);
            AlanBagla(se, "enIyiYazisi", enIyi);
            AlanBagla(se, "rekorYazisi", rekor.gameObject);
            panel.SetActive(false);   // editörde sahneyi kapatmasın; oyunda Goster() açar
        }

        var ekran = kok.GetComponent<SonucEkrani>();
        if (ekran == null) return;
        var skor = SkorCanvasi();
        if (skor != null) AlanBagla(ekran, "scoreManager", skor.GetComponent<ScoreManager>());
        DugmeyeBagla(kok, "Tekrar Oyna Button", new UnityEngine.Events.UnityAction(ekran.TekrarOyna));
        DugmeyeBagla(kok, "Karakter Değiştir Button", new UnityEngine.Events.UnityAction(ekran.KarakterDegistir));
    }

    static TextMeshProUGUI KartYazisi(Transform ebeveyn, string ad, string metin, Vector2 konum, Vector2 boyut, float punto, TMP_FontAsset fa, Material malzeme)
    {
        var go = YeniUI(ad, ebeveyn);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = konum;
        rt.sizeDelta = boyut;
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = metin;
        t.fontSize = punto;
        t.alignment = TextAlignmentOptions.Center;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        t.enableAutoSizing = true;
        t.fontSizeMin = punto * 0.6f;
        t.fontSizeMax = punto;
        t.raycastTarget = false;
        if (fa != null) { t.font = fa; if (malzeme != null) t.fontSharedMaterial = malzeme; }
        return t;
    }

    static void SonucDugmesi(Transform ebeveyn, string ad, string metin, TMP_FontAsset fa, Material duz)
    {
        var dugme = YeniUI(ad, ebeveyn);
        ((RectTransform)dugme.transform).sizeDelta = new Vector2(400f, 110f);
        var img = dugme.AddComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = new Color(0.96f, 0.62f, 0.22f);   // turuncu (kart kremken öne çıksın)
        var btn = dugme.AddComponent<Button>();
        btn.colors = DugmeRenkleri();
        var t = KartYazisi(dugme.transform, "Text (TMP)", metin, Vector2.zero, new Vector2(380f, 100f), 46f, fa, duz);
        t.color = Color.white;
    }

    // ---------------- Bizim ek 4: Sesler ----------------

    // "Ses Yöneticisi" (AudioSource + SesYoneticisi, klipler bağlı) ve altında "Rüzgâr" (döngü,
    // hep çalar, alçak). Player'a kayma döngüsü için AudioSource (Loop, Play On Awake, ses 0) + KaymaSesi.
    // Sesler Assets/Sesler'de; lisans SES_LISANS.txt. Ses seviyelerini Inspector'dan ayarla; ezilmez.
    const string SesYolu = "Assets/Sesler/";

    static void SesKur()
    {
        var yonetici = KokBul("Ses Yöneticisi");
        if (yonetici == null)
        {
            yonetici = new GameObject("Ses Yöneticisi");
            Undo.RegisterCreatedObjectUndo(yonetici, "Ses Yöneticisi");
            var src = yonetici.AddComponent<AudioSource>();
            src.playOnAwake = false;
            yonetici.AddComponent<SesYoneticisi>();

            var ruzgar = new GameObject("Rüzgâr");
            Undo.RegisterCreatedObjectUndo(ruzgar, "Rüzgâr");
            ruzgar.transform.SetParent(yonetici.transform, false);
            var rs = ruzgar.AddComponent<AudioSource>();
            rs.clip = Klip("ruzgar.wav");
            rs.loop = true;
            rs.playOnAwake = true;
            rs.volume = 0.25f;
        }

        var sy = yonetici.GetComponent<SesYoneticisi>();
        if (sy != null)
        {
            AlanBagla(sy, "taklaSesi", Klip("takla_vus.wav"));
            AlanBagla(sy, "guclendirmeSesi", Klip("guclendirme.wav"));
            AlanBagla(sy, "kazaSesi", Klip("kaza_tepsi.ogg"));
            AlanBagla(sy, "bitisCani", Klip("bitis_can.ogg"));
            AlanBagla(sy, "kazandinSesi", Klip("kazandin.ogg"));
            AlanBagla(sy, "kaybettinSesi", Klip("kaybettin.ogg"));
            var so = new SerializedObject(sy);
            var dizi = so.FindProperty("inisSesleri");
            if (dizi != null && dizi.arraySize == 0)
            {
                string[] adlar = { "inis_1.ogg", "inis_2.ogg", "inis_3.ogg" };
                dizi.arraySize = adlar.Length;
                for (int i = 0; i < adlar.Length; i++) dizi.GetArrayElementAtIndex(i).objectReferenceValue = Klip(adlar[i]);
                so.ApplyModifiedProperties();
            }
        }

        var player = GameObject.Find("Player");
        if (player != null && player.GetComponent<KaymaSesi>() == null)
        {
            var ks = player.GetComponent<AudioSource>();
            if (ks == null) ks = Undo.AddComponent<AudioSource>(player);
            ks.clip = Klip("kar_kayma.wav");
            ks.loop = true;
            ks.playOnAwake = true;
            ks.volume = 0f;   // KaymaSesi yerdeyken açar
            Undo.AddComponent<KaymaSesi>(player);
        }
    }

    static AudioClip Klip(string dosya)
    {
        var c = AssetDatabase.LoadAssetAtPath<AudioClip>(SesYolu + dosya);
        if (c == null) Debug.LogWarning("[Tepsi Kayağı] Ses yok: " + SesYolu + dosya);
        return c;
    }

    // ---------------- Bizim ek 5: Puan geri bildirimi ----------------

    static void PuanGeriBildirimiKur()
    {
        var player = GameObject.Find("Player");
        if (player == null) return;
        var pg = player.GetComponent<PuanGeriBildirimi>();
        if (pg == null) pg = Undo.AddComponent<PuanGeriBildirimi>(player);
        AlanBagla(pg, "font", FontVarligiBul());
    }

    // ---------------- Bizim ek 6: Engeller ----------------

    // Level tasarımı (level-tasarimi skill'i): önce güvenli olanı öğret, sonra cezalı olanı.
    // 1) x 30 kar yığını: sadece yavaşlatır, oyuncu engel fikrini cezasız öğrenir.
    // 2) x 150 çöp konteyneri: 1. rampanın inişinden ~22 birim sonra, düzlükte (havadayken görünür).
    // 3) x 180 kar yığını: tepeye tırmanışın başı.
    // 4) x 222 bank: geniş tepenin düz üstü, iniş yokuşa.
    // 5) x 505 çöp konteyneri: son büyük atlayıştan sonra bitiş düzlüğünde, fenerden önce son sınav.
    // Rampa iniş bölgelerine ve rampa dudaklarına engel yok (kör iniş = haksız ölüm).
    // Hız 15–22 birim/sn, kamera ~27 birim ileriyi gösteriyor → ~1.3–1.8 sn tepki süresi.
    // Engeller pist yüzeyine ışınla oturtulur, eğime göre döndürülür. "Engeller" bir kez kurulur.
    static void EngelleriKur()
    {
        var kok = KokBul("Engeller");
        if (kok != null) return;
        kok = new GameObject("Engeller");
        Undo.RegisterCreatedObjectUndo(kok, "Engeller");

        YumusakEngel(kok, "Kar Yığını 1", 30f);
        SertEngel(kok, "Çöp Konteyneri 1", "cop_konteyneri.png", 150f, 0.65f);
        YumusakEngel(kok, "Kar Yığını 2", 180f);
        SertEngel(kok, "Bank", "karli_bank.png", 222f, 0.7f);
        SertEngel(kok, "Çöp Konteyneri 2", "cop_konteyneri.png", 505f, 0.65f);
    }

    static GameObject EngelGorseli(GameObject kok, string ad, string resim, float x, float olcek)
    {
        var go = new GameObject(ad);
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.transform.SetParent(kok.transform, false);
        go.transform.localScale = Vector3.one * olcek;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(GucYolu + resim);
        sr.sortingOrder = 5;

        // Pist yüzeyine oturt, eğime göre döndür
        Physics2D.SyncTransforms();
        var hit = Physics2D.Raycast(new Vector2(x, 300f), Vector2.down, 1000f, LayerMask.GetMask("Floor"));
        Vector2 nokta = hit.collider != null ? hit.point : new Vector2(x, 0f);
        Vector2 normal = hit.collider != null ? hit.normal : Vector2.up;
        float yariBoy = sr.sprite != null ? sr.sprite.bounds.extents.y * olcek : 1f;
        go.transform.position = (Vector3)(nokta + normal * (yariBoy - 0.15f));   // biraz karın içine gömülü
        go.transform.rotation = Quaternion.FromToRotation(Vector3.up, normal);
        return go;
    }

    static void SertEngel(GameObject kok, string ad, string resim, float x, float olcek)
    {
        var go = EngelGorseli(kok, ad, resim, x, olcek);
        go.AddComponent<PolygonCollider2D>();   // çizimin saydam olmayan kısmına göre şekil
        go.AddComponent<Engel>();
    }

    static void YumusakEngel(GameObject kok, string ad, float x)
    {
        var go = EngelGorseli(kok, ad, "kar_yigini.png", x, 0.8f);
        var kutu = go.AddComponent<BoxCollider2D>();
        kutu.isTrigger = true;
        go.AddComponent<YavaslatanEngel>();
    }

    // ---------------- Bizim ek 7: Ana menü + duraklat ----------------

    // "Main Menu Canvas" (sıra 3): "Menü" paneli = ChatGPT arka plan resmi (zarf gibi ekranı doldurur,
    // MenuArkaPlanHareketi ile yavaş yakınlaşma + fare parallax'ı), kar yağışı, solda başlık ve
    // Oyna / Ayarlar / Çıkış, en iyi puan, sağ altta sürüm. "Ayarlar" paneli: efekt ve ortam sesi
    // kaydırıcıları, en iyiyi sıfırla, Geri. Bir kez kurulur; alanlar ve olaylar boşsa bağlanır.
    const string MenuResmi = ArtYolu + "Menu/ana_menu_arkaplan.png";

    static void AnaMenuKur()
    {
        var imp = AssetImporter.GetAtPath(MenuResmi) as TextureImporter;
        if (imp != null && (imp.textureType != TextureImporterType.Sprite || imp.mipmapEnabled))
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.mipmapEnabled = false;
            imp.maxTextureSize = 2048;
            imp.SaveAndReimport();
        }

        var kok = KokBul("Main Menu Canvas");
        var fa = FontVarligiBul();
        var duz = fa != null ? DuzFontMalzemesi(fa) : null;
        if (kok == null)
        {
            kok = YeniCanvas("Main Menu Canvas", 3);

            // --- Menü paneli ---
            var menu = TamEkran("Menü", kok.transform);
            var resim = YeniUI("Arka Plan Resmi", menu.transform);
            var rrt = (RectTransform)resim.transform;
            rrt.anchorMin = rrt.anchorMax = rrt.pivot = new Vector2(0.5f, 0.5f);
            var img = resim.AddComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(MenuResmi);
            img.raycastTarget = false;
            var fit = resim.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;   // ekranı taşırarak doldur, ezme
            fit.aspectRatio = 1672f / 941f;
            resim.AddComponent<MenuArkaPlanHareketi>();

            var kar = TamEkran("Kar Yağışı", menu.transform);
            var ky = kar.AddComponent<UIKarYagisi>();
            AlanBagla(ky, "taneResmi", AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"));

            var sol = YeniUI("Sol Panel", menu.transform);
            var srt = (RectTransform)sol.transform;
            srt.anchorMin = srt.anchorMax = new Vector2(0f, 0.5f);
            srt.pivot = new Vector2(0f, 0.5f);
            srt.anchoredPosition = new Vector2(110f, 30f);
            srt.sizeDelta = new Vector2(640f, 780f);

            var ust = KartYazisi(sol.transform, "Üst Başlık", "Muhtar Bey", new Vector2(0f, 320f), new Vector2(640f, 70f), 52f, fa, null);
            ust.color = new Color(1f, 0.97f, 0.9f);
            var baslik = KartYazisi(sol.transform, "Başlık", "Tepsi Kayağı", new Vector2(0f, 215f), new Vector2(640f, 160f), 128f, fa, null);
            baslik.enableVertexGradient = true;
            var u = new Color(1f, 0.86f, 0.35f); var a = new Color(0.96f, 0.55f, 0.16f);
            baslik.colorGradient = new VertexGradient(u, u, a, a);

            MenuDugmesi(sol.transform, "Oyna Button", "Oyna", new Vector2(0f, 45f), new Vector2(480f, 124f), true, fa, duz);
            MenuDugmesi(sol.transform, "Ayarlar Button", "Ayarlar", new Vector2(0f, -97f), new Vector2(440f, 104f), false, fa, duz);
            MenuDugmesi(sol.transform, "Çıkış Button", "Çıkış", new Vector2(0f, -231f), new Vector2(440f, 104f), false, fa, duz);

            var hap = YeniUI("En İyi", sol.transform);
            var hrt = (RectTransform)hap.transform;
            hrt.anchorMin = hrt.anchorMax = hrt.pivot = new Vector2(0.5f, 0.5f);
            hrt.anchoredPosition = new Vector2(0f, -345f);
            hrt.sizeDelta = new Vector2(360f, 64f);
            var hapImg = hap.AddComponent<Image>();
            hapImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            hapImg.type = Image.Type.Sliced;
            hapImg.color = new Color(1f, 0.97f, 0.9f, 0.85f);
            hapImg.raycastTarget = false;
            var enIyi = KartYazisi(hap.transform, "En İyi Yazısı", "En iyi: 0", Vector2.zero, new Vector2(340f, 56f), 38f, fa, duz);
            enIyi.color = new Color(0.45f, 0.25f, 0.12f);

            var surum = YeniUI("Sürüm", menu.transform);
            var vrt = (RectTransform)surum.transform;
            vrt.anchorMin = vrt.anchorMax = vrt.pivot = new Vector2(1f, 0f);
            vrt.anchoredPosition = new Vector2(-30f, 20f);
            vrt.sizeDelta = new Vector2(200f, 50f);
            var vt = surum.AddComponent<TextMeshProUGUI>();
            vt.text = "v1.0"; vt.fontSize = 30f; vt.alignment = TextAlignmentOptions.Right;
            vt.color = new Color(1f, 1f, 1f, 0.8f); vt.raycastTarget = false;
            if (fa != null) { vt.font = fa; vt.fontSharedMaterial = duz; }

            // --- Ayarlar paneli ---
            var ayar = TamEkran("Ayarlar", kok.transform);
            var karartma = ayar.AddComponent<Image>();
            karartma.color = new Color(0.08f, 0.1f, 0.18f, 0.6f);
            var kart = YeniUI("Kart", ayar.transform);
            var krt = (RectTransform)kart.transform;
            krt.anchorMin = krt.anchorMax = krt.pivot = new Vector2(0.5f, 0.5f);
            krt.sizeDelta = new Vector2(780f, 580f);
            var kartImg = kart.AddComponent<Image>();
            kartImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            kartImg.type = Image.Type.Sliced;
            kartImg.color = new Color(1f, 0.97f, 0.9f);
            var ab = KartYazisi(kart.transform, "Başlık", "Ayarlar", new Vector2(0f, 210f), new Vector2(700f, 120f), 84f, fa, null);
            ab.enableVertexGradient = true; ab.colorGradient = new VertexGradient(u, u, a, a);
            var l1 = KartYazisi(kart.transform, "Efekt Etiketi", "Efekt sesi", new Vector2(-180f, 90f), new Vector2(300f, 60f), 40f, fa, duz);
            l1.color = new Color(0.45f, 0.25f, 0.12f);
            Kaydirici(kart.transform, "Efekt Slider", new Vector2(140f, 90f));
            var l2 = KartYazisi(kart.transform, "Ortam Etiketi", "Ortam sesi", new Vector2(-180f, 0f), new Vector2(300f, 60f), 40f, fa, duz);
            l2.color = new Color(0.45f, 0.25f, 0.12f);
            Kaydirici(kart.transform, "Ortam Slider", new Vector2(140f, 0f));
            MenuDugmesi(kart.transform, "Sıfırla Button", "En iyiyi sıfırla", new Vector2(0f, -100f), new Vector2(400f, 80f), false, fa, duz);
            MenuDugmesi(kart.transform, "Geri Button", "Geri", new Vector2(0f, -205f), new Vector2(320f, 95f), true, fa, duz);
            ayar.SetActive(false);

            var am = kok.AddComponent<AnaMenu>();
            AlanBagla(am, "menuPaneli", menu);
            AlanBagla(am, "ayarlarPaneli", ayar);
            AlanBagla(am, "enIyiYazisi", enIyi);
        }

        var anaMenu = kok.GetComponent<AnaMenu>();
        if (anaMenu == null) return;
        AlanBagla(anaMenu, "secimCanvasi", KokBul(SecimCanvasAdi));
        foreach (var s in kok.GetComponentsInChildren<Slider>(true))
        {
            if (s.name == "Efekt Slider") { AlanBagla(anaMenu, "efektSlider", s); KaydiriciBagla(s, anaMenu.EfektSesiDegisti); }
            if (s.name == "Ortam Slider") { AlanBagla(anaMenu, "ortamSlider", s); KaydiriciBagla(s, anaMenu.OrtamSesiDegisti); }
        }
        DugmeyeBagla(kok, "Oyna Button", new UnityEngine.Events.UnityAction(anaMenu.Oyna));
        DugmeyeBagla(kok, "Ayarlar Button", new UnityEngine.Events.UnityAction(anaMenu.AyarlariAc));
        DugmeyeBagla(kok, "Çıkış Button", new UnityEngine.Events.UnityAction(anaMenu.Cikis));
        DugmeyeBagla(kok, "Sıfırla Button", new UnityEngine.Events.UnityAction(anaMenu.EnIyiyiSifirla));
        DugmeyeBagla(kok, "Geri Button", new UnityEngine.Events.UnityAction(anaMenu.AyarlariKapat));

        // Ayardaki ortam sesi rüzgâra uygulansın
        var sesKok = KokBul("Ses Yöneticisi");
        if (sesKok != null)
        {
            var r = sesKok.transform.Find("Rüzgâr");
            if (r != null) AlanBagla(sesKok.GetComponent<SesYoneticisi>(), "ortamKaynagi", r.GetComponent<AudioSource>());
        }
    }

    // ---------------- Bizim ek 7b: Menüde hareketli karakterler ----------------

    // Menü resmi 3 katmana ayrıldı (Claude, Aralık 2026): karaktersiz arka plan + Kerem + Muhtar
    // (şeffaf PNG). Karakterler "Arka Plan Resmi"nin çocuğu: resimle birlikte büyür ve kayar.
    // Çapalar resimdeki piksel kutusundan oranla hesaplanır, böylece her ekran boyutunda yerinde durur.
    // Bir kez kurulur; konumu/değerleri elle değiştirirsen ezilmez. Arka plan resmi sadece hâlâ eski
    // (karakterli) resimse karaktersiz olanla değişir.
    const string MenuBosResim = ArtYolu + "Menu/menu_arkaplan_bos.png";

    static void MenuKarakterleriKur()
    {
        foreach (var yol in new[] { MenuBosResim, ArtYolu + "Menu/menu_kerem.png", ArtYolu + "Menu/menu_muhtar.png" })
        {
            var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (imp != null && (imp.textureType != TextureImporterType.Sprite || imp.mipmapEnabled))
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.maxTextureSize = 2048;
                imp.SaveAndReimport();
            }
        }

        var kok = KokBul("Main Menu Canvas");
        if (kok == null) return;
        var resim = kok.transform.Find("Menü/Arka Plan Resmi");
        if (resim == null) return;

        var img = resim.GetComponent<Image>();
        var eski = AssetDatabase.LoadAssetAtPath<Sprite>(MenuResmi);
        var bos = AssetDatabase.LoadAssetAtPath<Sprite>(MenuBosResim);
        if (img != null && bos != null && (img.sprite == null || img.sprite == eski))
        {
            Undo.RecordObject(img, "Menü arka planı");
            img.sprite = bos;
            EditorUtility.SetDirty(img);
        }

        var knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        // Muhtar önce (arkada), Kerem sonra (önde). Kutular: resimdeki piksel (x, y üstten, genişlik, yükseklik).
        MenuKarakteri(resim, "Muhtar", "menu_muhtar.png", new RectInt(1113, 333, 307, 368),
            new Vector2(0.88f, 0.12f), 1.1f, 4.1f, knob);
        MenuKarakteri(resim, "Kerem", "menu_kerem.png", new RectInt(763, 460, 372, 430),
            new Vector2(0.92f, 0.1f), 0f, 3.4f, knob);
    }

    static void MenuKarakteri(Transform ebeveyn, string ad, string dosya, RectInt kutu, Vector2 tozNoktasi,
        float faz, float sure, Sprite knob)
    {
        if (ebeveyn.Find(ad) != null) return;   // zaten kurulmuş, elle ayarları koru
        const float W = 1672f, H = 941f;
        var amin = new Vector2(kutu.x / W, 1f - (kutu.y + kutu.height) / H);
        var amax = new Vector2((kutu.x + kutu.width) / W, 1f - kutu.y / H);
        var pivot = new Vector2(0.5f, 0.08f);   // tepsinin altı: sallanma buradan döner

        var toz = YeniUI(ad + " Kar Tozu", ebeveyn);
        var trt = (RectTransform)toz.transform;
        trt.anchorMin = amin; trt.anchorMax = amax; trt.pivot = pivot;
        trt.offsetMin = trt.offsetMax = Vector2.zero;

        var go = YeniUI(ad, ebeveyn);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = amin; rt.anchorMax = amax; rt.pivot = pivot;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var img = go.AddComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtYolu + "Menu/" + dosya);
        img.raycastTarget = false;

        var h = go.AddComponent<MenuKarakterHareketi>();
        AlanBagla(h, "tozAlani", trt);
        AlanBagla(h, "taneResmi", knob);
        var so = new SerializedObject(h);
        so.FindProperty("tozCikisNoktasi").vector2Value = tozNoktasi;
        so.FindProperty("faz").floatValue = faz;
        so.FindProperty("kaymaSuresi").floatValue = sure;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Kar yağışı karakterlerin önünde kalsın: Arka Plan Resmi'nin çocukları resmin içinde çizilir,
        // Kar Yağışı ise Menü'de resimden sonra geldiği için zaten önde.
    }

    // "Pause Canvas" (sıra 4, hep açık) + DuraklatMenusu; "Panel" başta kapalı.
    static void DuraklatKur()
    {
        var kok = KokBul("Pause Canvas");
        if (kok == null)
        {
            var fa = FontVarligiBul();
            var duz = fa != null ? DuzFontMalzemesi(fa) : null;
            kok = YeniCanvas("Pause Canvas", 4);
            var panel = TamEkran("Panel", kok.transform);
            var karartma = panel.AddComponent<Image>();
            karartma.color = new Color(0.08f, 0.1f, 0.18f, 0.55f);
            var kart = YeniUI("Kart", panel.transform);
            var krt = (RectTransform)kart.transform;
            krt.anchorMin = krt.anchorMax = krt.pivot = new Vector2(0.5f, 0.5f);
            krt.sizeDelta = new Vector2(660f, 560f);
            var kartImg = kart.AddComponent<Image>();
            kartImg.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            kartImg.type = Image.Type.Sliced;
            kartImg.color = new Color(1f, 0.97f, 0.9f);
            var b = KartYazisi(kart.transform, "Başlık", "Duraklatıldı", new Vector2(0f, 190f), new Vector2(600f, 120f), 84f, fa, null);
            var u = new Color(1f, 0.86f, 0.35f); var a = new Color(0.96f, 0.55f, 0.16f);
            b.enableVertexGradient = true; b.colorGradient = new VertexGradient(u, u, a, a);
            MenuDugmesi(kart.transform, "Devam Button", "Devam", new Vector2(0f, 50f), new Vector2(420f, 110f), true, fa, duz);
            MenuDugmesi(kart.transform, "Yeniden Başla Button", "Yeniden başla", new Vector2(0f, -80f), new Vector2(420f, 95f), false, fa, duz);
            MenuDugmesi(kart.transform, "Ana Menü Button", "Ana menü", new Vector2(0f, -205f), new Vector2(420f, 95f), false, fa, duz);
            var dm = kok.AddComponent<DuraklatMenusu>();
            AlanBagla(dm, "panel", panel);
            panel.SetActive(false);
        }
        var d = kok.GetComponent<DuraklatMenusu>();
        if (d == null) return;
        DugmeyeBagla(kok, "Devam Button", new UnityEngine.Events.UnityAction(d.Devam));
        DugmeyeBagla(kok, "Yeniden Başla Button", new UnityEngine.Events.UnityAction(d.YenidenBasla));
        DugmeyeBagla(kok, "Ana Menü Button", new UnityEngine.Events.UnityAction(d.AnaMenuyeDon));
    }

    // ---------------- Bizim ek 8: Arayüz stili ----------------

    // Düğme ve ikon resimleri ChatGPT'den (Muhammed, Aralık 2026); Claude arka planı temizleyip tek tek kesti.
    // Düğmeler 9-dilim (sliced): köşeler (kar kapakları) sabit kalır, orta kısım uzar. Kenar değerleri
    // piksel: (sol, alt, sağ, üst). Sadece hâlâ Unity'nin varsayılan UISprite'ını kullanan düğmeler
    // değişir; elle başka resim verdiğin düğmeye dokunulmaz. Animasyonlar DugmeEfekti'nde.
    const string UIYolu = ArtYolu + "UI/";
    static readonly Vector4 UzunKenar = new Vector4(180f, 50f, 180f, 118f);
    static readonly Vector4 KareKenar = new Vector4(115f, 75f, 115f, 108f);
    static readonly Vector4 RozetKenar = new Vector4(95f, 65f, 95f, 60f);

    static Sprite UIResmi(string dosya, Vector4 kenar)
    {
        string yol = UIYolu + dosya + ".png";
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp == null) { Debug.LogWarning("[Tepsi Kayağı] Resim yok: " + yol); return null; }
        bool degisti = false;
        if (imp.textureType != TextureImporterType.Sprite || imp.mipmapEnabled)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            degisti = true;
        }
        if (kenar != Vector4.zero && imp.spriteBorder == Vector4.zero) { imp.spriteBorder = kenar; degisti = true; }
        if (degisti) imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    static void ArayuzStili()
    {
        var turuncu = UIResmi("dugme_turuncu", UzunKenar);
        var krem = UIResmi("dugme_krem", UzunKenar);
        var kare = UIResmi("dugme_kare", KareKenar);
        var rozet = UIResmi("rozet_lacivert", RozetKenar);
        var ik = new Dictionary<string, Sprite>();
        foreach (var ad in new[] { "oyna", "ayar", "cikis", "duraklat", "yeniden", "ev", "geri", "kupa", "ses" })
            ik[ad] = UIResmi("ikon_" + ad, Vector4.zero);
        if (turuncu == null || krem == null) return;

        // Düğme sesleri
        var sesKok = KokBul("Ses Yöneticisi");
        var sy = sesKok != null ? sesKok.GetComponent<SesYoneticisi>() : null;
        if (sy != null)
        {
            AlanBagla(sy, "dugmeUzerineSesi", Klip("dugme_uzerine.wav"));
            AlanBagla(sy, "dugmeTikSesi", Klip("dugme_tik.wav"));
        }

        var don = DugmeEfekti.IkonHareketi.Don;
        var itt = DugmeEfekti.IkonHareketi.Ittir;
        var zip = DugmeEfekti.IkonHareketi.Zipla;
        // düğme adı → (ikon, hareket, dönüş açısı / itme yönü, nefes)
        var tablo = new Dictionary<string, (string ikon, DugmeEfekti.IkonHareketi h, float deger, bool nefes)>
        {
            { "Oyna Button", ("oyna", itt, 1f, true) },
            { "Ayarlar Button", ("ayar", don, 180f, false) },
            { "Çıkış Button", ("cikis", itt, 1f, false) },
            { "Sıfırla Button", ("yeniden", don, -360f, false) },
            { "Geri Button", ("geri", itt, -1f, false) },
            { "Devam Button", ("oyna", itt, 1f, false) },
            { "Yeniden Başla Button", ("yeniden", don, -360f, false) },
            { "Ana Menü Button", ("ev", zip, 0f, false) },
            { "Tekrar Oyna Button", ("yeniden", don, -360f, false) },
        };

        var varsayilan = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        foreach (var kokAdi in new[] { "Main Menu Canvas", "Pause Canvas", "Result Canvas", SecimCanvasAdi })
        {
            var kok = KokBul(kokAdi);
            if (kok == null) continue;
            foreach (var b in kok.GetComponentsInChildren<Button>(true))
            {
                var img = b.GetComponent<Image>();
                if (img != null && img.sprite == varsayilan)
                {
                    bool turuncuMu = img.color.b < 0.5f;   // eski renk: turuncu mu krem mi
                    DugmeResmi(b, img, turuncuMu ? turuncu : krem, UzunKenar);
                }
                tablo.TryGetValue(b.name, out var bilgi);
                Sprite ikon = null;
                if (bilgi.ikon != null) ik.TryGetValue(bilgi.ikon, out ikon);
                DugmeEfektiEkle(b, ikon, bilgi.ikon != null ? bilgi.h : DugmeEfekti.IkonHareketi.Yok, bilgi.deger, bilgi.nefes);
            }
        }

        // Ana menü: giriş animasyonu, "En iyi" rozeti, panel açılışları
        var ana = KokBul("Main Menu Canvas");
        if (ana != null)
        {
            var sol = ana.transform.Find("Menü/Sol Panel");
            if (sol != null && sol.GetComponent<MenuGiris>() == null) Undo.AddComponent<MenuGiris>(sol.gameObject);
            var hap = ana.transform.Find("Menü/Sol Panel/En İyi");
            if (hap != null && rozet != null)
            {
                var img = hap.GetComponent<Image>();
                if (img != null && img.sprite == varsayilan)
                {
                    Undo.RecordObject(img, "Rozet");
                    img.sprite = rozet;
                    img.type = Image.Type.Sliced;
                    img.color = Color.white;
                    img.pixelsPerUnitMultiplier = rozet.rect.height / ((RectTransform)hap).rect.height;
                    EditorUtility.SetDirty(img);
                    var yazi = hap.GetComponentInChildren<TextMeshProUGUI>(true);
                    if (yazi != null) { Undo.RecordObject(yazi, "Rozet yazısı"); yazi.color = Color.white; }
                    IkonEkle(hap, ik["kupa"], yazi != null ? yazi.rectTransform : null);
                }
            }
            PanelAcilisEkle(ana.transform.Find("Ayarlar/Kart"));
        }
        var dur = KokBul("Pause Canvas");
        if (dur != null)
        {
            PanelAcilisEkle(dur.transform.Find("Panel/Kart"));
            DuraklatDugmesiKur(dur, kare, ik["duraklat"]);
        }
        var son = KokBul("Result Canvas");
        if (son != null) PanelAcilisEkle(son.transform.Find("Panel/Kart"));
    }

    // Kendi renkleri resimde olduğu için Image rengi beyaz (boyama yok); üstüne gelince/basınca hafif koyulaşır.
    static ColorBlock YeniDugmeRenkleri()
    {
        var c = ColorBlock.defaultColorBlock;
        c.normalColor = Color.white;
        c.highlightedColor = Color.white;          // büyüme animasyonu yeterli
        c.selectedColor = Color.white;
        c.pressedColor = new Color(0.88f, 0.88f, 0.88f);
        c.disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.6f);
        c.fadeDuration = 0.06f;
        return c;
    }

    static void DugmeResmi(Button b, Image img, Sprite sp, Vector4 kenar)
    {
        var rt = (RectTransform)b.transform;
        Vector2 boyut = rt.rect.size;
        if (boyut.x < 1f || boyut.y < 1f) boyut = rt.sizeDelta;
        Undo.RecordObject(img, "Düğme resmi");
        img.sprite = sp;
        img.type = Image.Type.Sliced;
        img.color = Color.white;
        // Resmi düğme yüksekliğine göre ölçekle; kenarlar düğmeye sığmazsa biraz daha küçült
        img.pixelsPerUnitMultiplier = Mathf.Max(sp.rect.height / boyut.y,
            (kenar.x + kenar.z) / (0.7f * boyut.x), (kenar.y + kenar.w) / (0.85f * boyut.y));
        EditorUtility.SetDirty(img);
        Undo.RecordObject(b, "Düğme renkleri");
        b.colors = YeniDugmeRenkleri();
        EditorUtility.SetDirty(b);
    }

    static void DugmeEfektiEkle(Button b, Sprite ikon, DugmeEfekti.IkonHareketi h, float deger, bool nefes)
    {
        if (b.GetComponent<DugmeEfekti>() != null) return;   // zaten var, ayarlarına dokunma
        var yazi = b.GetComponentInChildren<TextMeshProUGUI>(true);
        RectTransform ikonRt = null;
        if (ikon != null && b.transform.Find("İkon") == null)
            ikonRt = IkonEkle(b.transform, ikon, yazi != null ? yazi.rectTransform : null);
        var e = Undo.AddComponent<DugmeEfekti>(b.gameObject);
        var so = new SerializedObject(e);
        if (ikonRt != null) so.FindProperty("ikon").objectReferenceValue = ikonRt;
        so.FindProperty("ikonHareketi").enumValueIndex = (int)h;
        if (h == DugmeEfekti.IkonHareketi.Don) so.FindProperty("donusAcisi").floatValue = deger;
        if (h == DugmeEfekti.IkonHareketi.Ittir) so.FindProperty("ittirYonu").floatValue = deger;
        so.FindProperty("nefesAl").boolValue = nefes;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // İkonu düğmenin soluna koyar, yazıyı biraz sağa kaydırır.
    static RectTransform IkonEkle(Transform dugme, Sprite ikon, RectTransform yazi)
    {
        if (ikon == null) return null;
        var drt = (RectTransform)dugme;
        float h = drt.rect.height > 1f ? drt.rect.height : drt.sizeDelta.y;
        float w = drt.rect.width > 1f ? drt.rect.width : drt.sizeDelta.x;
        var go = YeniUI("İkon", dugme);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        var img = go.AddComponent<Image>();
        img.sprite = ikon;
        img.preserveAspect = true;
        img.raycastTarget = false;
        IkonYerlestir(drt, rt, yazi);
        return rt;
    }

    // ---------------- Bizim ek 8b: Arayüz hizalama ----------------

    // İkon + yazı bir grup olarak düğmenin ortasına konur; grup kar kapağının (sol köşe) altına girmez.
    // Kar kapağının ekrandaki genişliği = resimdeki kenar pikseli / Pixels Per Unit Multiplier.
    static void IkonYerlestir(RectTransform dugme, RectTransform ikon, RectTransform yaziRt)
    {
        float w = dugme.rect.width > 1f ? dugme.rect.width : dugme.sizeDelta.x;
        float h = dugme.rect.height > 1f ? dugme.rect.height : dugme.sizeDelta.y;
        var img = dugme.GetComponent<Image>();
        float kapak = 0f;
        if (img != null && img.sprite != null && img.type == Image.Type.Sliced)
            kapak = img.sprite.border.x / Mathf.Max(0.01f, img.pixelsPerUnitMultiplier);
        float boy = h * 0.5f, bosluk = h * 0.12f;
        float yaziW = w * 0.5f;
        var yazi = yaziRt != null ? yaziRt.GetComponent<TextMeshProUGUI>() : null;
        if (yazi != null)
        {
            // Yeni oluşturulan yazıda TMP henüz ölçülmemiş olabilir; tam puntoyla ölçmek için
            // otomatik boyutu geçici kapat, ölç, geri aç (yoksa genişlik çok küçük çıkıyordu).
            bool oto = yazi.enableAutoSizing;
            float punto = yazi.fontSize;
            yazi.enableAutoSizing = false;
            yazi.fontSize = oto ? yazi.fontSizeMax : punto;
            yazi.ForceMeshUpdate();
            yaziW = yazi.GetPreferredValues(yazi.text, 9999f, h).x;
            yazi.enableAutoSizing = oto;
            yazi.fontSize = punto;
            if (yaziW < h * 0.5f) yaziW = yazi.text.Length * yazi.fontSizeMax * 0.55f;   // yine de ölçülemediyse tahmin
        }
        yaziW = Mathf.Min(yaziW, w - 2f * kapak - boy - bosluk);
        float grup = boy + bosluk + yaziW;
        float bas = Mathf.Max(kapak + 4f, (w - grup) * 0.5f);
        float y = -h * 0.03f;   // kar kapakları üstte; yüzün ortası biraz aşağıda

        Undo.RecordObject(ikon, "İkon yeri");
        ikon.sizeDelta = new Vector2(boy, boy);
        ikon.anchoredPosition = new Vector2(bas + boy * 0.5f, y);
        if (yaziRt != null)
        {
            Undo.RecordObject(yaziRt, "Yazı yeri");
            yaziRt.anchorMin = yaziRt.anchorMax = yaziRt.pivot = new Vector2(0.5f, 0.5f);
            yaziRt.sizeDelta = new Vector2(yaziW + 24f, yaziRt.sizeDelta.y);
            yaziRt.anchoredPosition = new Vector2(bas + boy + bosluk + yaziW * 0.5f - w * 0.5f, y);
        }
    }

    static bool Yakin(Vector2 a, Vector2 b) { return (a - b).sqrMagnitude < 0.25f; }

    // Bir kerelik düzeltme: sadece benim koyduğum ilk değerlerde duran objeler taşınır,
    // elle oynadıklarına dokunulmaz. Tekrar basınca bir şey değişmez.
    static void ArayuzHizala()
    {
        // 1) Eski formüldeki yerinde duran ikonları bul (boyut değişmeden önce)
        var duzelecek = new List<RectTransform>();
        foreach (var kokAdi in new[] { "Main Menu Canvas", "Pause Canvas", "Result Canvas" })
        {
            var kok = KokBul(kokAdi);
            if (kok == null) continue;
            foreach (var ikon in kok.GetComponentsInChildren<RectTransform>(true))
            {
                if (ikon.name != "İkon" || ikon.parent == null) continue;
                var drt = (RectTransform)ikon.parent;
                if (drt.name == "Duraklat Button") continue;   // ortada, yazısız
                float w = drt.rect.width > 1f ? drt.rect.width : drt.sizeDelta.x;
                float h = drt.rect.height > 1f ? drt.rect.height : drt.sizeDelta.y;
                float eskiBoy = h * 0.55f;
                var eskiYer = new Vector2(Mathf.Max(w * 0.1f, 24f) + eskiBoy * 0.5f, h * 0.03f);
                if (!Yakin(ikon.anchoredPosition, eskiYer) || !Yakin(ikon.sizeDelta, new Vector2(eskiBoy, eskiBoy))) continue;
                var yazi = drt.GetComponentInChildren<TextMeshProUGUI>(true);
                if (yazi != null && !Yakin(yazi.rectTransform.anchoredPosition, new Vector2(eskiBoy * 0.45f, 0f))) continue;
                duzelecek.Add(ikon);
            }
        }

        // 2) Düğmeleri eşit aralıklı yeni yerlerine taşı
        var ana = KokBul("Main Menu Canvas");
        var sol = ana != null ? ana.transform.Find("Menü/Sol Panel") : null;
        if (sol != null)
        {
            Tasi(sol, "Oyna Button", new Vector2(0f, 50f), new Vector2(460f, 120f), new Vector2(0f, 45f), new Vector2(480f, 124f));
            Tasi(sol, "Ayarlar Button", new Vector2(0f, -90f), new Vector2(420f, 100f), new Vector2(0f, -97f), new Vector2(440f, 104f));
            Tasi(sol, "Çıkış Button", new Vector2(0f, -210f), new Vector2(420f, 100f), new Vector2(0f, -231f), new Vector2(440f, 104f));
            Tasi(sol, "En İyi", new Vector2(0f, -320f), new Vector2(360f, 64f), new Vector2(0f, -345f), new Vector2(360f, 64f));
        }
        var dur = KokBul("Pause Canvas");
        if (dur != null)
            Tasi(dur.transform.Find("Panel/Kart"), "Ana Menü Button", new Vector2(0f, -195f), new Vector2(420f, 95f), new Vector2(0f, -205f), new Vector2(420f, 95f));

        // 3) İkon + yazıyı yeni boyuta göre yerleştir
        foreach (var ikon in duzelecek)
        {
            var drt = (RectTransform)ikon.parent;
            var yazi = drt.GetComponentInChildren<TextMeshProUGUI>(true);
            IkonYerlestir(drt, ikon, yazi != null ? yazi.rectTransform : null);
        }
    }

    // ---------------- Bizim ek 9: Panel ve kaydırıcı görselleri ----------------

    // ChatGPT'nin ayar seti (Muhammed, Aralık 2026): buzlu krem kart, turuncu başlık şeridi, ray + dolgu +
    // kartopu tutamak, sessiz ve rüzgâr ikonları. Kartlar (Ayarlar, Duraklat, Sonuç) aynı resmi kullanır.
    // Hep aynı kural: sadece benim ilk koyduğum değerlerde duranlar değişir, elle ayarladıkların kalır.
    const float KartOlcegi = 1.6f;   // kart resmi PPU çarpanı: buz sarkıtları ve kar bu boyda

    static void PanelGorselleri()
    {
        var panel = UIResmi("panel_krem", new Vector4(222f, 106f, 222f, 214f));
        var serit = UIResmi("serit_turuncu", new Vector4(242f, 0f, 242f, 0f));
        var ray = UIResmi("kaydirici_ray", new Vector4(50f, 0f, 50f, 0f));
        var dolgu = UIResmi("kaydirici_dolgu", new Vector4(50f, 0f, 50f, 0f));
        var kartopu = UIResmi("kaydirici_kartopu", Vector4.zero);
        var sessiz = UIResmi("ikon_sessiz", Vector4.zero);
        var ruzgar = UIResmi("ikon_ruzgar", Vector4.zero);
        var hoparlor = UIResmi("ikon_ses", Vector4.zero);
        if (panel == null) return;

        // --- Ayarlar kartı ---
        var ana = KokBul("Main Menu Canvas");
        var kart = ana != null ? ana.transform.Find("Ayarlar/Kart") : null;
        if (kart != null)
        {
            KartGiydir(kart, panel, new Vector2(780f, 580f), new Vector2(780f, 620f));
            BaslikSeridi(kart, serit, new Vector2(0f, 210f), new Vector2(700f, 120f), 300f, 560f);
            Tasi(kart, "Efekt Etiketi", new Vector2(-180f, 90f), new Vector2(300f, 60f), new Vector2(-150f, 140f), new Vector2(230f, 60f));
            Tasi(kart, "Ortam Etiketi", new Vector2(-180f, 0f), new Vector2(300f, 60f), new Vector2(-150f, 45f), new Vector2(230f, 60f));
            Tasi(kart, "Efekt Slider", new Vector2(140f, 90f), new Vector2(360f, 30f), new Vector2(145f, 140f), new Vector2(360f, 40f));
            Tasi(kart, "Ortam Slider", new Vector2(140f, 0f), new Vector2(360f, 30f), new Vector2(145f, 45f), new Vector2(360f, 40f));
            foreach (var s in kart.GetComponentsInChildren<Slider>(true)) KaydiriciGiydir(s, ray, dolgu, kartopu);
            var efekt = kart.Find("Efekt Slider");
            var ortam = kart.Find("Ortam Slider");
            if (efekt != null) SesIkonuEkle(kart, "Efekt İkonu", new Vector2(-310f, 140f), efekt.GetComponent<Slider>(), hoparlor, sessiz);
            if (ortam != null) SesIkonuEkle(kart, "Ortam İkonu", new Vector2(-310f, 45f), ortam.GetComponent<Slider>(), ruzgar, null);

            // "En iyiyi sıfırla": daha küçük, ikonsuz, ortalı yazı (ikon sığmıyordu)
            if (Tasi(kart, "Sıfırla Button", new Vector2(0f, -100f), new Vector2(400f, 80f), new Vector2(0f, -65f), new Vector2(360f, 70f)))
            {
                var sb = kart.Find("Sıfırla Button");
                var ik = sb.Find("İkon");
                if (ik != null) Undo.DestroyObjectImmediate(ik.gameObject);
                var y = sb.GetComponentInChildren<TextMeshProUGUI>(true);
                if (y != null)
                {
                    Undo.RecordObject(y.rectTransform, "Sıfırla yazısı");
                    y.rectTransform.anchoredPosition = new Vector2(0f, -2f);
                    y.rectTransform.sizeDelta = new Vector2(300f, 56f);
                }
            }
            if (Tasi(kart, "Geri Button", new Vector2(0f, -205f), new Vector2(320f, 95f), new Vector2(0f, -172f), new Vector2(300f, 95f)))
                IkonuYenidenYerlestir(kart.Find("Geri Button"));

            var am = ana.GetComponent<AnaMenu>();
            var sif = kart.Find("Sıfırla Button");
            if (am != null && sif != null) AlanBagla(am, "sifirlaYazisi", sif.GetComponentInChildren<TextMeshProUGUI>(true));
        }

        // --- Duraklat kartı ---
        var dur = KokBul("Pause Canvas");
        var dkart = dur != null ? dur.transform.Find("Panel/Kart") : null;
        if (dkart != null)
        {
            KartGiydir(dkart, panel, new Vector2(660f, 560f), new Vector2(660f, 600f));
            BaslikSeridi(dkart, serit, new Vector2(0f, 190f), new Vector2(600f, 120f), 290f, 600f);
            Tasi(dkart, "Devam Button", new Vector2(0f, 50f), new Vector2(420f, 110f), new Vector2(0f, 120f), new Vector2(420f, 110f));
            Tasi(dkart, "Yeniden Başla Button", new Vector2(0f, -80f), new Vector2(420f, 95f), new Vector2(0f, -15f), new Vector2(420f, 95f));
            if (!Tasi(dkart, "Ana Menü Button", new Vector2(0f, -205f), new Vector2(420f, 95f), new Vector2(0f, -140f), new Vector2(420f, 95f)))
                Tasi(dkart, "Ana Menü Button", new Vector2(0f, -195f), new Vector2(420f, 95f), new Vector2(0f, -140f), new Vector2(420f, 95f));
        }

        // --- Sonuç kartı ---
        var son = KokBul("Result Canvas");
        var skart = son != null ? son.transform.Find("Panel/Kart") : null;
        if (skart != null) KartGiydir(skart, panel, new Vector2(940f, 640f), new Vector2(940f, 680f));
    }

    // Seçim kartları dik (460×590): uzun düğme resmi gerilince kar kapakları kanat gibi büyüyordu.
    // Dik kart resmi (panel_krem) daha küçük ölçekte; ad ve açıklama alt kenarın üstüne çıkar.
    static void KarakterKartlari()
    {
        var kok = KokBul(SecimCanvasAdi);
        var panel = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "panel_krem.png");
        var krem = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "dugme_krem.png");
        if (kok == null || panel == null) return;
        foreach (var b in kok.GetComponentsInChildren<Button>(true))
        {
            if (b.name != "Kerem Button" && b.name != "Muhtar Button") continue;
            var img = b.GetComponent<Image>();
            if (img == null || img.sprite != krem) continue;   // elle değişmiş ya da zaten yapılmış
            Undo.RecordObject(img, "Kart resmi");
            img.sprite = panel;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 2f;
            EditorUtility.SetDirty(img);
            Tasi(b.transform, "Image", new Vector2(0f, 75f), new Vector2(400f, 400f), new Vector2(0f, 100f), new Vector2(360f, 360f));
            Tasi(b.transform, "Text (TMP)", new Vector2(0f, 70f), new Vector2(440f, 80f), new Vector2(0f, 108f), new Vector2(420f, 80f));
            Tasi(b.transform, "Açıklama", new Vector2(0f, 22f), new Vector2(440f, 50f), new Vector2(0f, 60f), new Vector2(400f, 46f));
        }
    }

    // ---------------- Bizim ek 10: Ayarlar her yerden + dil seçimi ----------------

    // Ayarlar penceresi Main Menu Canvas'tan "Settings Canvas"a (sıra 5, hep açık) taşınır; böylece oyun
    // sırasında (Main Menu Canvas kapalıyken) duraklatma ekranından da açılabilir. Karta "Dil" satırı
    // (Türkçe / English) eklenir, duraklatma kartına "Ayarlar" düğmesi gelir. Sabit yazılara CeviriYazisi
    // takılır (anahtar, yazının şu anki Türkçe metninden bulunur).
    static void AyarlarVeDil()
    {
        var fa = FontVarligiBul();
        var duz = fa != null ? DuzFontMalzemesi(fa) : null;
        var turuncu = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "dugme_turuncu.png");
        var krem = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "dugme_krem.png");
        var serit = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "serit_turuncu.png");
        var ayarIkonu = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "ikon_ayar.png");

        // 1) Settings Canvas + AyarlarMenusu, Ayarlar penceresini buraya taşı
        var ayarKok = KokBul("Settings Canvas");
        if (ayarKok == null) ayarKok = YeniCanvas("Settings Canvas", 5);
        var am = ayarKok.GetComponent<AyarlarMenusu>();
        if (am == null) am = Undo.AddComponent<AyarlarMenusu>(ayarKok);
        var ana = KokBul("Main Menu Canvas");
        var eskiYer = ana != null ? ana.transform.Find("Ayarlar") : null;
        if (eskiYer != null)
        {
            Undo.SetTransformParent(eskiYer, ayarKok.transform, "Ayarları taşı");
            var rt = (RectTransform)eskiYer;
            Undo.RecordObject(rt, "Ayarları taşı");
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
        }
        var ayar = ayarKok.transform.Find("Ayarlar");
        if (ayar == null) return;
        var kart = ayar.Find("Kart");
        AlanBagla(am, "panel", ayar.gameObject);

        // 2) Kartı uzat, satırları kaydır (Dil satırına yer aç)
        if (kart != null)
        {
            Tasi(ayar, "Kart", Vector2.zero, new Vector2(780f, 620f), Vector2.zero, new Vector2(780f, 720f), false);
            if (serit != null)
            {
                float ppu = serit.rect.width / 560f;
                Tasi(kart, "Şerit", new Vector2(0f, 300f), new Vector2(560f, serit.rect.height / ppu), new Vector2(0f, 350f), new Vector2(560f, serit.rect.height / ppu), false);
                Tasi(kart, "Başlık", new Vector2(0f, 300f - 11f / ppu), new Vector2(560f * 0.62f, 100f), new Vector2(0f, 350f - 11f / ppu), new Vector2(560f * 0.62f, 100f));
            }
            Tasi(kart, "Efekt Etiketi", new Vector2(-150f, 140f), new Vector2(230f, 60f), new Vector2(-150f, 185f), new Vector2(230f, 60f));
            Tasi(kart, "Efekt Slider", new Vector2(145f, 140f), new Vector2(360f, 40f), new Vector2(145f, 185f), new Vector2(360f, 40f));
            Tasi(kart, "Efekt İkonu", new Vector2(-310f, 140f), new Vector2(62f, 62f), new Vector2(-310f, 185f), new Vector2(62f, 62f));
            // Müzik satırı eklendiyse Ortam zaten 45'te duruyor (ek 12); tekrar 95'e itme
            if (kart.Find("Müzik Slider") == null)
            {
                Tasi(kart, "Ortam Etiketi", new Vector2(-150f, 45f), new Vector2(230f, 60f), new Vector2(-150f, 95f), new Vector2(230f, 60f));
                Tasi(kart, "Ortam Slider", new Vector2(145f, 45f), new Vector2(360f, 40f), new Vector2(145f, 95f), new Vector2(360f, 40f));
                Tasi(kart, "Ortam İkonu", new Vector2(-310f, 45f), new Vector2(62f, 62f), new Vector2(-310f, 95f), new Vector2(62f, 62f));
            }
            Tasi(kart, "Sıfırla Button", new Vector2(0f, -65f), new Vector2(360f, 70f), new Vector2(0f, -95f), new Vector2(360f, 70f));
            Tasi(kart, "Geri Button", new Vector2(0f, -172f), new Vector2(300f, 95f), new Vector2(0f, -195f), new Vector2(300f, 95f));

            // Dil satırı: "Dil" + Türkçe / English düğmeleri (seçili olan turuncu)
            if (kart.Find("Dil Etiketi") == null)
            {
                var et = KartYazisi(kart, "Dil Etiketi", "Dil", new Vector2(-150f, 5f), new Vector2(230f, 60f), 40f, fa, duz);
                et.color = new Color(0.45f, 0.25f, 0.12f);
                DilDugmesi(kart, "Türkçe Button", "Türkçe", new Vector2(60f, 5f), krem, fa, duz);
                DilDugmesi(kart, "English Button", "English", new Vector2(250f, 5f), krem, fa, duz);
            }
            foreach (var s in kart.GetComponentsInChildren<Slider>(true))
            {
                if (s.name == "Efekt Slider") AlanBagla(am, "efektSlider", s);
                if (s.name == "Ortam Slider") AlanBagla(am, "ortamSlider", s);
            }
            var sif = kart.Find("Sıfırla Button");
            if (sif != null) AlanBagla(am, "sifirlaYazisi", sif.GetComponentInChildren<TextMeshProUGUI>(true));
            var tr = kart.Find("Türkçe Button");
            var en = kart.Find("English Button");
            if (tr != null) AlanBagla(am, "turkceDugmesi", tr.GetComponent<Image>());
            if (en != null) AlanBagla(am, "ingilizceDugmesi", en.GetComponent<Image>());
            AlanBagla(am, "seciliResim", turuncu);
            AlanBagla(am, "normalResim", krem);
            DugmeyeBagla(ayarKok, "Türkçe Button", new UnityEngine.Events.UnityAction(am.TurkceSec));
            DugmeyeBagla(ayarKok, "English Button", new UnityEngine.Events.UnityAction(am.IngilizceSec));
            // Geri / Sıfırla / kaydırıcılar hâlâ AnaMenu'ye bağlı; AnaMenu bunları AyarlarMenusu'na aktarır
            // (kapalı objedeki metot da çağrılabilir, o yüzden oyun içinde de çalışır).
        }

        // 3) Duraklatma kartına "Ayarlar" düğmesi
        var dur = KokBul("Pause Canvas");
        var dm = dur != null ? dur.GetComponent<DuraklatMenusu>() : null;
        var dkart = dur != null ? dur.transform.Find("Panel/Kart") : null;
        if (dkart != null && dm != null)
        {
            if (dkart.Find("Ayarlar Button") == null)
            {
                Tasi(dur.transform.Find("Panel"), "Kart", Vector2.zero, new Vector2(660f, 600f), Vector2.zero, new Vector2(660f, 700f), false);
                if (serit != null)
                {
                    float ppu = serit.rect.width / 600f;
                    Tasi(dkart, "Şerit", new Vector2(0f, 290f), new Vector2(600f, serit.rect.height / ppu), new Vector2(0f, 340f), new Vector2(600f, serit.rect.height / ppu), false);
                    Tasi(dkart, "Başlık", new Vector2(0f, 290f - 11f / ppu), new Vector2(600f * 0.62f, 100f), new Vector2(0f, 340f - 11f / ppu), new Vector2(600f * 0.62f, 100f));
                }
                Tasi(dkart, "Devam Button", new Vector2(0f, 120f), new Vector2(420f, 110f), new Vector2(0f, 165f), new Vector2(420f, 110f));
                Tasi(dkart, "Yeniden Başla Button", new Vector2(0f, -15f), new Vector2(420f, 95f), new Vector2(0f, 35f), new Vector2(420f, 95f));
                Tasi(dkart, "Ana Menü Button", new Vector2(0f, -140f), new Vector2(420f, 95f), new Vector2(0f, -215f), new Vector2(420f, 95f));
                MenuDugmesi(dkart, "Ayarlar Button", "Ayarlar", new Vector2(0f, -90f), new Vector2(420f, 95f), false, fa, duz);
                var b = dkart.Find("Ayarlar Button").GetComponent<Button>();
                if (krem != null) DugmeResmi(b, b.GetComponent<Image>(), krem, UzunKenar);
                DugmeEfektiEkle(b, ayarIkonu, DugmeEfekti.IkonHareketi.Don, 180f, false);
            }
            DugmeyeBagla(dur, "Ayarlar Button", new UnityEngine.Events.UnityAction(dm.Ayarlar));
            // Düzeltme (ek 10b): ilk kurulumda yazı ölçülemediği için ikon yazının üstüne binmişti
            var ab = dkart.Find("Ayarlar Button");
            var ay = ab != null ? ab.GetComponentInChildren<TextMeshProUGUI>(true) : null;
            if (ay != null && ay.rectTransform.sizeDelta.x < 150f) IkonuYenidenYerlestir(ab);
        }

        // 4) Sabit yazılara çeviri
        foreach (var kokAdi in new[] { "Main Menu Canvas", "Settings Canvas", "Pause Canvas", "Result Canvas", SecimCanvasAdi, SkorCanvasAdi })
        {
            var kok = KokBul(kokAdi);
            if (kok == null) continue;
            foreach (var t in kok.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (t.GetComponent<CeviriYazisi>() != null) continue;
                string anahtar = Dil.AnahtarBul(t.text);
                if (anahtar == null) continue;
                var c = Undo.AddComponent<CeviriYazisi>(t.gameObject);
                var so = new SerializedObject(c);
                so.FindProperty("anahtar").stringValue = anahtar;
                so.ApplyModifiedPropertiesWithoutUndo();
                if (!t.enableAutoSizing)   // İngilizcesi uzun olursa taşmasın
                {
                    Undo.RecordObject(t, "Otomatik boyut");
                    t.fontSizeMax = t.fontSize;
                    t.fontSizeMin = t.fontSize * 0.5f;
                    t.enableAutoSizing = true;
                }
            }
        }
    }

    // Sonuç kartı: başlık kartın kar kapaklarına ve buz sarkıtlarına biniyordu → turuncu şerit.
    // Başlık metni kodla değiştiği için (kazandın/kaybettin) çeviri bileşeni olmamalı (yanlış metni yazıyordu).
    // "Change Character" düğmeye sığmıyordu → düğmeler 420 geniş, yazı alanı kenarlardan içeride.
    static void SonucDuzelt()
    {
        var son = KokBul("Result Canvas");
        var kart = son != null ? son.transform.Find("Panel/Kart") : null;
        if (kart == null) return;
        var baslik = kart.Find("Başlık");
        var cev = baslik != null ? baslik.GetComponent<CeviriYazisi>() : null;
        if (cev != null) Undo.DestroyObjectImmediate(cev);
        BaslikSeridi(kart, AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "serit_turuncu.png"),
            new Vector2(0f, 210f), new Vector2(880f, 140f), 330f, 760f, 0.72f);

        var dugmeler = kart.Find("Düğmeler");
        if (dugmeler == null) return;
        foreach (Transform d in dugmeler)
        {
            var rt = (RectTransform)d;
            if (!Yakin(rt.sizeDelta, new Vector2(400f, 110f))) continue;   // elle değişmiş
            Undo.RecordObject(rt, "Sonuç düğmesi");
            rt.sizeDelta = new Vector2(420f, 110f);
            var img = d.GetComponent<Image>();
            if (img != null && img.sprite != null && img.sprite.border != Vector4.zero)
            {
                var kenar = img.sprite.border;
                Undo.RecordObject(img, "Sonuç düğmesi");
                img.pixelsPerUnitMultiplier = Mathf.Max(img.sprite.rect.height / 110f, (kenar.x + kenar.z) / (0.7f * 420f), (kenar.y + kenar.w) / (0.85f * 110f));
            }
            var yazi = d.GetComponentInChildren<TextMeshProUGUI>(true);
            if (yazi != null)
            {
                Undo.RecordObject(yazi, "Sonuç yazısı");
                yazi.fontSizeMin = 24f;
                if (d.Find("İkon") == null)
                {
                    Undo.RecordObject(yazi.rectTransform, "Sonuç yazısı");
                    yazi.rectTransform.anchoredPosition = new Vector2(0f, -3f);
                    yazi.rectTransform.sizeDelta = new Vector2(340f, 80f);
                }
            }
            if (d.Find("İkon") != null) IkonuYenidenYerlestir(d);
        }
    }

    // Ek 11b: KameraSiniri (Main Camera'yı sonradan itmek) yetmedi; asıl doğru yol Cinemachine'in kendi
    // "Confiner 2D" eklentisi: kamera görüntüsünü bir şeklin içinde tutar. Şekil = pistin sol kenarından
    // başlayan büyük bir dikdörtgen (PolygonCollider2D, tetikleyici, hiçbir şeyi itmez).
    // Cinemachine türlerine adıyla (reflection) erişiyoruz ki paket olmadan da derlensin.
    static void KameraSinirlayici()
    {
        var pist = GameObject.Find("Seviye Sprite Şekli");
        var r = pist != null ? pist.GetComponent<Renderer>() : null;
        System.Type cmTip = TipBul("Unity.Cinemachine.CinemachineCamera");
        System.Type sinirTip = TipBul("Unity.Cinemachine.CinemachineConfiner2D");
        if (r == null || cmTip == null || sinirTip == null) return;
        var cm = Object.FindFirstObjectByType(cmTip) as Component;
        if (cm == null) return;

        var go = GameObject.Find("Kamera Sınırı");
        if (go == null)
        {
            go = new GameObject("Kamera Sınırı");
            Undo.RegisterCreatedObjectUndo(go, "Kamera Sınırı");
            go.layer = LayerMask.NameToLayer("Ignore Raycast");
            var poli = go.AddComponent<PolygonCollider2D>();
            poli.isTrigger = true;   // fizik olarak hiçbir şeye dokunmaz
            var b = r.bounds;
            float sol = b.min.x + 0.3f;
            poli.points = new[]
            {
                new Vector2(sol, b.min.y - 60f), new Vector2(b.max.x + 300f, b.min.y - 60f),
                new Vector2(b.max.x + 300f, b.max.y + 300f), new Vector2(sol, b.max.y + 300f),
            };
        }
        var sinir = cm.GetComponent(sinirTip);
        if (sinir == null) sinir = Undo.AddComponent(cm.gameObject, sinirTip);
        var so = new SerializedObject(sinir);
        var shape = so.FindProperty("BoundingShape2D");
        if (shape != null && shape.objectReferenceValue == null)
        {
            shape.objectReferenceValue = go.GetComponent<PolygonCollider2D>();
            so.ApplyModifiedProperties();
        }
        var tazele = sinirTip.GetMethod("InvalidateBoundingShapeCache");
        if (tazele != null) tazele.Invoke(sinir, null);

        // Eski deneme (KameraSiniri) artık gereksiz: kapat, Cinemachine ile çekişmesin
        var kam = KokBul("Main Camera");
        var ks = kam != null ? kam.GetComponent<KameraSiniri>() : null;
        if (ks != null && ks.enabled) { Undo.RecordObject(ks, "Kapat"); ks.enabled = false; }
    }

    // ---------------- Bizim ek 12: Müzik ----------------

    // Muhammed'in getirdiği iki döngü parça (Assets/Muzik): menu_muzigi.wav (90 BPM, sakin),
    // oyun_muzigi.wav (tempolu). İçe aktarma: Streaming (belleğe tamamen yüklenmez) + Vorbis sıkıştırma
    // (oyun boyutu küçük kalsın; WAV'ı Unity kendisi sıkıştırır, döngü dikişsiz kalır).
    const string MuzikYolu = "Assets/Muzik/";

    static AudioClip MuzikParcasi(string dosya)
    {
        string yol = MuzikYolu + dosya;
        var imp = AssetImporter.GetAtPath(yol) as AudioImporter;
        if (imp == null) { Debug.LogWarning("[Tepsi Kayağı] Müzik yok: " + yol); return null; }
        var ayar = imp.defaultSampleSettings;
        if (ayar.loadType != AudioClipLoadType.Streaming || ayar.compressionFormat != AudioCompressionFormat.Vorbis)
        {
            ayar.loadType = AudioClipLoadType.Streaming;
            ayar.compressionFormat = AudioCompressionFormat.Vorbis;
            ayar.quality = 0.6f;
            imp.defaultSampleSettings = ayar;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
    }

    static void MuzikKur()
    {
        var go = KokBul("Müzik Yöneticisi");
        if (go == null)
        {
            go = new GameObject("Müzik Yöneticisi");
            Undo.RegisterCreatedObjectUndo(go, "Müzik Yöneticisi");
            go.AddComponent<MuzikYoneticisi>();
        }
        var my = go.GetComponent<MuzikYoneticisi>();
        AlanBagla(my, "menuMuzigi", MuzikParcasi("menu_muzigi.wav"));
        AlanBagla(my, "oyunMuzigi", MuzikParcasi("oyun_muzigi.wav"));

        // Ayarlar kartına Müzik satırı (en üstte); kart uzar, diğer satırlar aşağı kayar
        var ayarKok = KokBul("Settings Canvas");
        var ayar = ayarKok != null ? ayarKok.transform.Find("Ayarlar") : null;
        var kart = ayar != null ? ayar.Find("Kart") : null;
        var am = ayarKok != null ? ayarKok.GetComponent<AyarlarMenusu>() : null;
        if (kart == null || am == null) return;
        if (kart.Find("Müzik Slider") == null)
        {
            Tasi(ayar, "Kart", Vector2.zero, new Vector2(780f, 720f), Vector2.zero, new Vector2(780f, 800f), false);
            var serit = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "serit_turuncu.png");
            if (serit != null)
            {
                float ppu = serit.rect.width / 560f;
                Tasi(kart, "Şerit", new Vector2(0f, 350f), new Vector2(560f, serit.rect.height / ppu), new Vector2(0f, 390f), new Vector2(560f, serit.rect.height / ppu), false);
                Tasi(kart, "Başlık", new Vector2(0f, 350f - 11f / ppu), new Vector2(560f * 0.62f, 100f), new Vector2(0f, 390f - 11f / ppu), new Vector2(560f * 0.62f, 100f));
            }
            // satır: eski y → yeni y
            void Satir(string ad, float eskiY, float yeniY, float x, Vector2 boyut) =>
                Tasi(kart, ad, new Vector2(x, eskiY), boyut, new Vector2(x, yeniY), boyut);
            Satir("Efekt İkonu", 185f, 130f, -310f, new Vector2(62f, 62f));
            Satir("Efekt Etiketi", 185f, 130f, -150f, new Vector2(230f, 60f));
            Satir("Efekt Slider", 185f, 130f, 145f, new Vector2(360f, 40f));
            Satir("Ortam İkonu", 95f, 45f, -310f, new Vector2(62f, 62f));
            Satir("Ortam Etiketi", 95f, 45f, -150f, new Vector2(230f, 60f));
            Satir("Ortam Slider", 95f, 45f, 145f, new Vector2(360f, 40f));
            Satir("Dil İkonu", 5f, -40f, -310f, new Vector2(58f, 58f));
            Satir("Dil Etiketi", 5f, -40f, -150f, new Vector2(230f, 60f));
            Satir("Türkçe Button", 5f, -40f, 60f, new Vector2(180f, 70f));
            Satir("English Button", 5f, -40f, 250f, new Vector2(180f, 70f));
            Satir("Sıfırla Button", -95f, -135f, 0f, new Vector2(360f, 70f));
            Satir("Geri Button", -195f, -235f, 0f, new Vector2(300f, 95f));

            var fa = FontVarligiBul();
            var duz = fa != null ? DuzFontMalzemesi(fa) : null;
            var et = KartYazisi(kart, "Müzik Etiketi", "Müzik", new Vector2(-150f, 215f), new Vector2(230f, 60f), 40f, fa, duz);
            et.color = new Color(0.45f, 0.25f, 0.12f);
            var cev = Undo.AddComponent<CeviriYazisi>(et.gameObject);
            var cso = new SerializedObject(cev);
            cso.FindProperty("anahtar").stringValue = "muzik";
            cso.ApplyModifiedPropertiesWithoutUndo();

            Kaydirici(kart, "Müzik Slider", new Vector2(145f, 215f));
            var s = kart.Find("Müzik Slider").GetComponent<Slider>();
            ((RectTransform)s.transform).sizeDelta = new Vector2(360f, 40f);
            KaydiriciGiydir(s,
                AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "kaydirici_ray.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "kaydirici_dolgu.png"),
                AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "kaydirici_kartopu.png"));
            SesIkonuEkle(kart, "Müzik İkonu", new Vector2(-310f, 215f), s, UIResmi("ikon_muzik", Vector4.zero), null);
        }
        var ms = kart.Find("Müzik Slider");
        if (ms != null)
        {
            // Onarım: eski sürümde ikinci "Sahneyi Kur" Ortam satırını 95'e geri itiyordu,
            // Efekt satırıyla üst üste biniyordu. 95'te kalmışsa 45'e indir (elle taşıdıysan dokunmaz).
            Tasi(kart, "Ortam Etiketi", new Vector2(-150f, 95f), new Vector2(230f, 60f), new Vector2(-150f, 45f), new Vector2(230f, 60f));
            Tasi(kart, "Ortam Slider", new Vector2(145f, 95f), new Vector2(360f, 40f), new Vector2(145f, 45f), new Vector2(360f, 40f));
            Tasi(kart, "Ortam İkonu", new Vector2(-310f, 95f), new Vector2(62f, 62f), new Vector2(-310f, 45f), new Vector2(62f, 62f));

            var s = ms.GetComponent<Slider>();
            AlanBagla(am, "muzikSlider", s);
            KaydiriciBagla(s, am.MuzikSesiDegisti);
        }
    }

    // ---------------- Bizim ek 13: Yıldızlar ----------------

    // Görseller ChatGPT (Muhammed): dolu yıldız (kar kapaklı), boş yuva, küçük yıldız, parıltı.
    // Dolu ve boş aynı kutuda kesildi, üst üste tam oturur. Zil sesleri Claude üretti (do-mi-sol).
    static void YildizlarKur()
    {
        var dolu = UIResmi("yildiz_dolu", Vector4.zero);
        var bos = UIResmi("yildiz_bos", Vector4.zero);
        var kucuk = UIResmi("yildiz_kucuk", Vector4.zero);
        var parilti = UIResmi("yildiz_parilti", Vector4.zero);
        if (dolu == null || bos == null) return;

        // Zil sesleri
        var sesKok = KokBul("Ses Yöneticisi");
        var sy = sesKok != null ? sesKok.GetComponent<SesYoneticisi>() : null;
        if (sy != null)
        {
            var so = new SerializedObject(sy);
            var dizi = so.FindProperty("yildizSesleri");
            if (dizi != null && dizi.arraySize == 0)
            {
                dizi.arraySize = 3;
                for (int i = 0; i < 3; i++) dizi.GetArrayElementAtIndex(i).objectReferenceValue = Klip("yildiz_" + (i + 1) + ".wav");
                so.ApplyModifiedProperties();
            }
        }

        // --- Sonuç kartı: başlık şeridinin altına 3 yıldız yuvası ---
        var son = KokBul("Result Canvas");
        var panel = son != null ? son.transform.Find("Panel") : null;
        var kart = panel != null ? panel.Find("Kart") : null;
        var se = son != null ? son.GetComponent<SonucEkrani>() : null;
        if (kart != null && kart.Find("Yıldızlar") == null)
        {
            Tasi(panel, "Kart", Vector2.zero, new Vector2(940f, 680f), Vector2.zero, new Vector2(940f, 760f), false);
            var serit = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "serit_turuncu.png");
            if (serit != null)
            {
                float ppu = serit.rect.width / 760f;
                Tasi(kart, "Şerit", new Vector2(0f, 330f), new Vector2(760f, serit.rect.height / ppu), new Vector2(0f, 370f), new Vector2(760f, serit.rect.height / ppu), false);
                Tasi(kart, "Başlık", new Vector2(0f, 330f - 11f / ppu), new Vector2(760f * 0.72f, 100f), new Vector2(0f, 370f - 11f / ppu), new Vector2(760f * 0.72f, 100f));
            }

            var grup = YeniUI("Yıldızlar", kart);
            var grt = (RectTransform)grup.transform;
            grt.anchorMin = grt.anchorMax = grt.pivot = new Vector2(0.5f, 0.5f);
            grt.anchoredPosition = new Vector2(0f, 180f);
            grt.sizeDelta = new Vector2(420f, 140f);
            var yg = grup.AddComponent<YildizGostergesi>();
            var dolular = new Image[3];
            var piriltilar = new Image[3];
            float[] x = { -135f, 0f, 135f }, y = { -8f, 10f, -8f }, boy = { 104f, 124f, 104f }, aci = { 10f, 0f, -10f };
            for (int i = 0; i < 3; i++)
            {
                var yuva = YeniUI("Yuva " + (i + 1), grup.transform);
                var yrt = (RectTransform)yuva.transform;
                yrt.anchorMin = yrt.anchorMax = yrt.pivot = new Vector2(0.5f, 0.5f);
                yrt.anchoredPosition = new Vector2(x[i], y[i]);
                yrt.sizeDelta = new Vector2(boy[i], boy[i]);
                yrt.localRotation = Quaternion.Euler(0f, 0f, aci[i]);
                var yi = yuva.AddComponent<Image>();
                yi.sprite = bos; yi.preserveAspect = true; yi.raycastTarget = false;

                var p = YeniUI("Parıltı", yuva.transform);
                var prt = (RectTransform)p.transform;
                prt.anchorMin = prt.anchorMax = prt.pivot = new Vector2(0.5f, 0.5f);
                prt.sizeDelta = new Vector2(boy[i] * 1.6f, boy[i] * 1.6f);
                var pi = p.AddComponent<Image>();
                pi.sprite = parilti; pi.preserveAspect = true; pi.raycastTarget = false;
                p.SetActive(false);

                var d = YeniUI("Dolu", yuva.transform);
                var drt = (RectTransform)d.transform;
                drt.anchorMin = Vector2.zero; drt.anchorMax = Vector2.one; drt.offsetMin = drt.offsetMax = Vector2.zero;
                var di = d.AddComponent<Image>();
                di.sprite = dolu; di.preserveAspect = true; di.raycastTarget = false;
                d.SetActive(false);

                dolular[i] = di; piriltilar[i] = pi;
            }
            var yso = new SerializedObject(yg);
            var a1 = yso.FindProperty("dolular"); a1.arraySize = 3;
            var a2 = yso.FindProperty("piriltilar"); a2.arraySize = 3;
            for (int i = 0; i < 3; i++)
            {
                a1.GetArrayElementAtIndex(i).objectReferenceValue = dolular[i];
                a2.GetArrayElementAtIndex(i).objectReferenceValue = piriltilar[i];
            }
            yso.ApplyModifiedPropertiesWithoutUndo();
        }
        var ygr = kart != null ? kart.Find("Yıldızlar") : null;
        if (se != null && ygr != null) AlanBagla(se, "yildizlar", ygr.GetComponent<YildizGostergesi>());

        // --- Karakter seçim kartları: ismin üstünde küçük yıldız sırası ---
        var secim = KokBul(SecimCanvasAdi);
        if (secim == null) return;
        foreach (var b in secim.GetComponentsInChildren<Button>(true))
        {
            int karakter = b.name == "Kerem Button" ? 0 : b.name == "Muhtar Button" ? 1 : -1;
            if (karakter < 0 || b.transform.Find("Yıldızlar") != null) continue;
            var rt = (RectTransform)b.transform;
            if (Yakin(rt.sizeDelta, new Vector2(460f, 590f)))   // kartı uzat, yıldızlara yer aç
            {
                Undo.RecordObject(rt, "Kart boyu");
                rt.sizeDelta = new Vector2(460f, 640f);
            }
            var grup = YeniUI("Yıldızlar", b.transform);
            var grt = (RectTransform)grup.transform;
            grt.anchorMin = grt.anchorMax = grt.pivot = new Vector2(0.5f, 0f);
            grt.anchoredPosition = new Vector2(0f, 192f);   // ismin hemen üstü (alt kenardan)
            grt.sizeDelta = new Vector2(170f, 48f);
            var resimler = new Image[3];
            for (int i = 0; i < 3; i++)
            {
                var g = YeniUI("Yıldız " + (i + 1), grup.transform);
                var r = (RectTransform)g.transform;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
                r.anchoredPosition = new Vector2((i - 1) * 52f, 0f);
                r.sizeDelta = new Vector2(46f, 46f);
                var im = g.AddComponent<Image>();
                im.sprite = bos; im.preserveAspect = true; im.raycastTarget = false;
                resimler[i] = im;
            }
            var ky = grup.AddComponent<KarakterYildizlari>();
            var kso = new SerializedObject(ky);
            kso.FindProperty("karakter").intValue = karakter;
            kso.FindProperty("dolu").objectReferenceValue = kucuk != null ? kucuk : dolu;
            kso.FindProperty("bos").objectReferenceValue = bos;
            var arr = kso.FindProperty("yildizlar"); arr.arraySize = 3;
            for (int i = 0; i < 3; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = resimler[i];
            kso.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    // Karakter resmi biraz küçülüp yukarı çıkar; yıldızlar büyür ve resimle isim arasına rahat oturur.
    static void KartYildizHizala()
    {
        var secim = KokBul(SecimCanvasAdi);
        if (secim == null) return;
        foreach (var b in secim.GetComponentsInChildren<Button>(true))
        {
            if (b.name != "Kerem Button" && b.name != "Muhtar Button") continue;
            var grup = b.transform.Find("Yıldızlar") as RectTransform;
            if (grup == null) continue;
            if (!Tasi(b.transform, "Yıldızlar", new Vector2(0f, 192f), new Vector2(170f, 48f), new Vector2(0f, 190f), new Vector2(210f, 64f))) continue;
            Tasi(b.transform, "Image", new Vector2(0f, 100f), new Vector2(360f, 360f), new Vector2(0f, 118f), new Vector2(320f, 320f));
            for (int i = 0; i < 3; i++)
                Tasi(grup, "Yıldız " + (i + 1), new Vector2((i - 1) * 52f, 0f), new Vector2(46f, 46f), new Vector2((i - 1) * 66f, 0f), new Vector2(60f, 60f));
        }
    }

    // ---------------- Bizim ek 14: İlerleme çubuğu ----------------

    // Görseller ChatGPT (Muhammed). Ray resminde içteki oluk: soldan 58, sağdan 55 piksel (9-dilim
    // ölçeğiyle küçülür), üstten yüksekliğin %44'ü, alttan %23'ü. Dolgu bu oluğun içinde uzar.
    static void IlerlemeKur()
    {
        var ray = UIResmi("ilerleme_ray", new Vector4(262f, 0f, 262f, 0f));
        var dolguR = UIResmi("ilerleme_dolgu", new Vector4(72f, 0f, 72f, 0f));
        var kerem = UIResmi("rozet_kerem", Vector4.zero);
        var muhtar = UIResmi("rozet_muhtar", Vector4.zero);
        var bitisIk = UIResmi("ikon_bitis", Vector4.zero);
        var enUzak = UIResmi("ikon_enuzak", Vector4.zero);
        var kok = KokBul(SkorCanvasAdi);
        if (kok == null || ray == null || dolguR == null) return;
        if (kok.transform.Find("İlerleme") != null) return;   // kurulmuş; elle ayarlarını koru

        const float W = 900f, H = 56f;
        float ppu = ray.rect.height / H;
        float ust = H * 0.444f, alt = H * 0.227f;

        var bar = YeniUI("İlerleme", kok.transform);
        var brt = (RectTransform)bar.transform;
        brt.anchorMin = brt.anchorMax = new Vector2(0.5f, 1f);
        brt.pivot = new Vector2(0.5f, 0.5f);
        brt.anchoredPosition = new Vector2(0f, -205f);
        brt.sizeDelta = new Vector2(W, H);
        var bi = bar.AddComponent<Image>();
        bi.sprite = ray; bi.type = Image.Type.Sliced; bi.pixelsPerUnitMultiplier = ppu; bi.raycastTarget = false;

        var alan = YeniUI("Alan", bar.transform);
        var art = (RectTransform)alan.transform;
        art.anchorMin = Vector2.zero; art.anchorMax = Vector2.one;
        art.offsetMin = new Vector2(58f / ppu, alt);
        art.offsetMax = new Vector2(-55f / ppu, -ust);
        float olukH = H - ust - alt;

        var dolgu = YeniUI("Dolgu", alan.transform);
        var drt = (RectTransform)dolgu.transform;
        drt.anchorMin = Vector2.zero; drt.anchorMax = new Vector2(0f, 1f);
        drt.offsetMin = drt.offsetMax = Vector2.zero;
        var di = dolgu.AddComponent<Image>();
        di.sprite = dolguR; di.type = Image.Type.Sliced; di.pixelsPerUnitMultiplier = dolguR.rect.height / olukH; di.raycastTarget = false;

        var bitis = YeniUI("Bitiş", bar.transform);
        var bitrt = (RectTransform)bitis.transform;
        bitrt.anchorMin = bitrt.anchorMax = new Vector2(1f, 0.5f);
        bitrt.pivot = new Vector2(0f, 0.5f);
        bitrt.anchoredPosition = new Vector2(2f, 10f);
        bitrt.sizeDelta = new Vector2(62f, 80f);
        var biti = bitis.AddComponent<Image>();
        biti.sprite = bitisIk; biti.preserveAspect = true; biti.raycastTarget = false;

        var bayrak = YeniUI("En Uzak", alan.transform);
        var bart = (RectTransform)bayrak.transform;
        bart.anchorMin = bart.anchorMax = new Vector2(0f, 1f);
        bart.pivot = new Vector2(0.5f, 0f);   // ok ucu çubuğun üst kenarına değsin
        bart.anchoredPosition = new Vector2(0f, ust - 6f);
        bart.sizeDelta = new Vector2(40f, 58f);
        var bai = bayrak.AddComponent<Image>();
        bai.sprite = enUzak; bai.preserveAspect = true; bai.raycastTarget = false;

        var rozet = YeniUI("Rozet", alan.transform);
        var rrt = (RectTransform)rozet.transform;
        rrt.anchorMin = rrt.anchorMax = new Vector2(0f, 0.5f);
        rrt.pivot = new Vector2(0.5f, 0.5f);
        rrt.sizeDelta = new Vector2(74f, 74f);
        var ri = rozet.AddComponent<Image>();
        ri.sprite = kerem; ri.preserveAspect = true; ri.raycastTarget = false;

        var ic = bar.AddComponent<IlerlemeCubugu>();
        var so = new SerializedObject(ic);
        so.FindProperty("dolgu").objectReferenceValue = drt;
        so.FindProperty("rozet").objectReferenceValue = rrt;
        so.FindProperty("rozetResmi").objectReferenceValue = ri;
        so.FindProperty("keremRozeti").objectReferenceValue = kerem;
        so.FindProperty("muhtarRozeti").objectReferenceValue = muhtar;
        so.FindProperty("bayrak").objectReferenceValue = bart;
        var oyuncu = GameObject.Find("Player");
        var bitisCizgisi = GameObject.Find("Bitiş Çizgisi");
        if (oyuncu != null) so.FindProperty("oyuncu").objectReferenceValue = oyuncu.transform;
        if (bitisCizgisi != null) so.FindProperty("bitis").objectReferenceValue = bitisCizgisi.transform;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Takip Kamerası'na OyunHissi (darbe kaynağı otomatik gelir) + Impulse Listener (sarsıntıyı uygulayan).
    static void OyunHissiKur()
    {
        System.Type cmTip = TipBul("Unity.Cinemachine.CinemachineCamera");
        System.Type dinleyiciTip = TipBul("Unity.Cinemachine.CinemachineImpulseListener");
        var cm = cmTip != null ? Object.FindFirstObjectByType(cmTip) as Component : null;
        if (cm == null) return;
        if (cm.GetComponent<OyunHissi>() == null) Undo.AddComponent<OyunHissi>(cm.gameObject);
        if (dinleyiciTip != null && cm.GetComponent(dinleyiciTip) == null) Undo.AddComponent(cm.gameObject, dinleyiciTip);
    }

    // ---------------- Bizim ek 16: Kontrol ipucu ----------------

    // Tuş görselleri ChatGPT (Muhammed). Şerit lacivert rozet; içinde 4 grup (tuşlar + yazı) yan yana.
    // Yatay Layout Group + Content Size Fitter: yazılar dile göre uzayıp kısalınca şerit kendini ayarlar.
    static void KontrolIpucuKur()
    {
        var kok = KokBul(SkorCanvasAdi);
        if (kok == null || kok.transform.Find("Kontrol İpucu") != null) return;
        var rozet = AssetDatabase.LoadAssetAtPath<Sprite>(UIYolu + "rozet_lacivert.png");
        var sol = UIResmi("tus_sol", Vector4.zero);
        var sag = UIResmi("tus_sag", Vector4.zero);
        var yukari = UIResmi("tus_yukari", Vector4.zero);
        var bosluk = UIResmi("tus_bosluk", Vector4.zero);
        var bos = UIResmi("tus_bos", Vector4.zero);
        var fa = FontVarligiBul();
        var duz = fa != null ? DuzFontMalzemesi(fa) : null;
        const float H = 120f, T = 78f;   // şerit ve tuş yüksekliği

        var go = YeniUI("Kontrol İpucu", kok.transform);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 40f);
        rt.sizeDelta = new Vector2(1200f, H);
        var bg = go.AddComponent<Image>();
        bg.sprite = rozet; bg.type = Image.Type.Sliced; bg.raycastTarget = false;
        if (rozet != null) bg.pixelsPerUnitMultiplier = rozet.rect.height / H;
        bg.color = new Color(1f, 1f, 1f, 0.95f);
        var hl = go.AddComponent<HorizontalLayoutGroup>();
        hl.padding = new RectOffset(60, 60, 0, 6);
        hl.spacing = 46f;
        hl.childAlignment = TextAnchor.MiddleCenter;
        hl.childControlWidth = true; hl.childControlHeight = false;
        hl.childForceExpandWidth = false; hl.childForceExpandHeight = false;
        var csf = go.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

        RectTransform Tus(Transform grup, string ad, Sprite sp, string yazi)
        {
            var t = YeniUI(ad, grup);
            var trt = (RectTransform)t.transform;
            float w = sp != null ? T * sp.rect.width / sp.rect.height : T;
            trt.sizeDelta = new Vector2(w, T);
            var im = t.AddComponent<Image>();
            im.sprite = sp; im.preserveAspect = true; im.raycastTarget = false;
            var le = t.AddComponent<LayoutElement>();
            le.preferredWidth = w; le.preferredHeight = T;
            if (yazi != null)
            {
                var y = KartYazisi(t.transform, "Yazı", yazi, new Vector2(0f, 2f), new Vector2(w - 30f, T * 0.5f), 30f, fa, duz);
                y.color = new Color(0.3f, 0.17f, 0.08f);
            }
            return trt;
        }
        Transform Grup(string ad)
        {
            var g = YeniUI(ad, go.transform);
            ((RectTransform)g.transform).sizeDelta = new Vector2(10f, H);
            var gh = g.AddComponent<HorizontalLayoutGroup>();
            gh.spacing = 10f; gh.childAlignment = TextAnchor.MiddleCenter;
            gh.childControlWidth = true; gh.childControlHeight = false;
            gh.childForceExpandWidth = false; gh.childForceExpandHeight = false;
            return g.transform;
        }
        void Etiket(Transform grup, string anahtar, string metin)
        {
            var e = YeniUI("Etiket", grup);
            ((RectTransform)e.transform).sizeDelta = new Vector2(10f, 60f);
            var t = e.AddComponent<TextMeshProUGUI>();
            t.text = metin; t.fontSize = 40f; t.color = Color.white; t.raycastTarget = false;
            t.alignment = TextAlignmentOptions.Left;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            if (fa != null) { t.font = fa; t.fontSharedMaterial = duz; }
            var c = e.AddComponent<CeviriYazisi>();
            var cso = new SerializedObject(c);
            cso.FindProperty("anahtar").stringValue = anahtar;
            cso.ApplyModifiedPropertiesWithoutUndo();
        }

        var g1 = Grup("Döndür"); var tSol = Tus(g1, "Sol", sol, null); var tSag = Tus(g1, "Sağ", sag, null); Etiket(g1, "dondur", "Döndür");
        var g2 = Grup("Hızlan"); var tYuk = Tus(g2, "Yukarı", yukari, null); Etiket(g2, "hizlan", "Hızlan");
        var g3 = Grup("Zıpla"); var tBos = Tus(g3, "Boşluk", bosluk, "Space"); Etiket(g3, "zipla", "Zıpla");
        var g4 = Grup("Duraklat"); var tEsc = Tus(g4, "Esc", bos, "Esc"); Etiket(g4, "duraklat", "Duraklat");

        var ki = go.AddComponent<KontrolIpucu>();
        var so = new SerializedObject(ki);
        so.FindProperty("sol").objectReferenceValue = tSol;
        so.FindProperty("sag").objectReferenceValue = tSag;
        so.FindProperty("yukari").objectReferenceValue = tYuk;
        so.FindProperty("bosluk").objectReferenceValue = tBos;
        so.FindProperty("esc").objectReferenceValue = tEsc;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void KameraSiniriKur()
    {
        var kam = KokBul("Main Camera");
        var pist = GameObject.Find("Seviye Sprite Şekli");
        if (kam == null || pist == null) return;
        var ks = kam.GetComponent<KameraSiniri>();
        if (ks == null) ks = Undo.AddComponent<KameraSiniri>(kam);
        AlanBagla(ks, "pist", pist.GetComponent<Renderer>());
    }

    static void DilIkonuEkle()
    {
        var ayarKok = KokBul("Settings Canvas");
        var kart = ayarKok != null ? ayarKok.transform.Find("Ayarlar/Kart") : null;
        if (kart == null || kart.Find("Dil Etiketi") == null || kart.Find("Dil İkonu") != null) return;
        var sp = UIResmi("ikon_dil", Vector4.zero);
        if (sp == null) return;
        var et = (RectTransform)kart.Find("Dil Etiketi");
        var go = YeniUI("Dil İkonu", kart);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(-310f, et.anchoredPosition.y);
        rt.sizeDelta = new Vector2(58f, 58f);
        var img = go.AddComponent<Image>();
        img.sprite = sp; img.preserveAspect = true; img.raycastTarget = false;
    }

    static void IkonDuzeniEkle()
    {
        foreach (var kokAdi in new[] { "Main Menu Canvas", "Settings Canvas", "Pause Canvas", "Result Canvas", SecimCanvasAdi })
        {
            var kok = KokBul(kokAdi);
            if (kok == null) continue;
            foreach (var ikon in kok.GetComponentsInChildren<RectTransform>(true))
            {
                if (ikon.name != "İkon" || ikon.parent == null) continue;
                var ust = ikon.parent;
                if (ust.name == "Duraklat Button" || ust.GetComponent<IkonYaziDuzeni>() != null) continue;
                var yazi = ust.GetComponentInChildren<TextMeshProUGUI>(true);
                if (yazi == null) continue;
                var d = Undo.AddComponent<IkonYaziDuzeni>(ust.gameObject);
                var so = new SerializedObject(d);
                so.FindProperty("ikon").objectReferenceValue = ikon;
                so.FindProperty("yazi").objectReferenceValue = yazi;
                so.FindProperty("boyOrani").floatValue = ust.name == "En İyi" ? 0.62f : 0.5f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }

    static void DilDugmesi(Transform kart, string ad, string metin, Vector2 yer, Sprite krem, TMP_FontAsset fa, Material duz)
    {
        MenuDugmesi(kart, ad, metin, yer, new Vector2(180f, 70f), false, fa, duz);
        var b = kart.Find(ad).GetComponent<Button>();
        if (krem != null) DugmeResmi(b, b.GetComponent<Image>(), krem, UzunKenar);
        DugmeEfektiEkle(b, null, DugmeEfekti.IkonHareketi.Yok, 0f, false);
    }

    static void KartGiydir(Transform kart, Sprite panel, Vector2 eskiBoyut, Vector2 yeniBoyut)
    {
        var img = kart.GetComponent<Image>();
        var varsayilan = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        if (img == null || img.sprite != varsayilan) return;
        Undo.RecordObject(img, "Kart resmi");
        img.sprite = panel;
        img.type = Image.Type.Sliced;
        img.color = Color.white;
        img.pixelsPerUnitMultiplier = KartOlcegi;
        EditorUtility.SetDirty(img);
        var rt = (RectTransform)kart;
        if (Yakin(rt.sizeDelta, eskiBoyut)) { Undo.RecordObject(rt, "Kart boyu"); rt.sizeDelta = yeniBoyut; }
    }

    // Başlığın arkasına turuncu şerit; başlık yazısı şeridin ortasına, beyaz (turuncu üstünde okunsun).
    static void BaslikSeridi(Transform kart, Sprite serit, Vector2 eskiYer, Vector2 eskiBoyut, float seritY, float seritW, float yaziOrani = 0.62f)
    {
        var baslik = kart.Find("Başlık") as RectTransform;
        if (serit == null || baslik == null || kart.Find("Şerit") != null) return;
        if (!Yakin(baslik.anchoredPosition, eskiYer) || !Yakin(baslik.sizeDelta, eskiBoyut)) return;
        float ppu = serit.rect.width / seritW;
        var go = YeniUI("Şerit", kart);
        go.transform.SetSiblingIndex(baslik.GetSiblingIndex());   // başlığın arkasında
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(seritW, serit.rect.height / ppu);
        rt.anchoredPosition = new Vector2(0f, seritY);
        var img = go.AddComponent<Image>();
        img.sprite = serit;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = ppu;
        img.raycastTarget = false;

        Undo.RecordObject(baslik, "Başlık yeri");
        baslik.anchoredPosition = new Vector2(0f, seritY - 11f / ppu);   // şeridin gövdesi resmin ortasından biraz aşağıda
        baslik.sizeDelta = new Vector2(seritW * yaziOrani, 100f);
        var t = baslik.GetComponent<TextMeshProUGUI>();
        if (t != null)
        {
            Undo.RecordObject(t, "Başlık rengi");
            t.enableVertexGradient = false;
            t.color = Color.white;
            t.enableAutoSizing = true;
            t.fontSizeMin = Mathf.Min(t.fontSizeMin, 30f);   // İngilizcesi uzun olabilir
        }
    }

    static void KaydiriciGiydir(Slider s, Sprite ray, Sprite dolgu, Sprite kartopu)
    {
        var bg = s.transform.Find("Background");
        var bgImg = bg != null ? bg.GetComponent<Image>() : null;
        var eski = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        if (bgImg == null || bgImg.sprite != eski || ray == null) return;   // elle değişmiş ya da zaten yapılmış
        float h = ((RectTransform)s.transform).sizeDelta.y;
        float ppu = ray.rect.height / Mathf.Max(1f, h);

        Undo.RecordObject(bgImg, "Kaydırıcı rayı");
        bgImg.sprite = ray; bgImg.type = Image.Type.Sliced; bgImg.color = Color.white; bgImg.pixelsPerUnitMultiplier = ppu;
        TamDoldur((RectTransform)bg);

        var alan = s.transform.Find("Fill Area") as RectTransform;
        if (alan != null) TamDoldur(alan);
        var fill = s.fillRect;
        if (fill != null && dolgu != null)
        {
            var fi = fill.GetComponent<Image>();
            Undo.RecordObject(fi, "Kaydırıcı dolgusu");
            fi.sprite = dolgu; fi.type = Image.Type.Sliced; fi.color = Color.white; fi.pixelsPerUnitMultiplier = ppu;
            Undo.RecordObject(fill, "Kaydırıcı dolgusu");
            fill.sizeDelta = new Vector2(0f, 0f);
        }
        var tutAlan = s.transform.Find("Handle Slide Area") as RectTransform;
        if (tutAlan != null)
        {
            Undo.RecordObject(tutAlan, "Tutamak alanı");
            tutAlan.offsetMin = new Vector2(20f, 0f);
            tutAlan.offsetMax = new Vector2(-20f, 0f);
        }
        var tut = s.handleRect;
        if (tut != null && kartopu != null)
        {
            var ti = tut.GetComponent<Image>();
            Undo.RecordObject(ti, "Kartopu");
            ti.sprite = kartopu; ti.type = Image.Type.Simple; ti.color = Color.white; ti.preserveAspect = true;
            Undo.RecordObject(tut, "Kartopu");
            float boy = h * 1.6f;
            tut.sizeDelta = new Vector2(boy, boy - h);   // tutamak dikeyde rayın boyuna gerili; fazlası taşar
        }
        Undo.RecordObject(s, "Kaydırıcı renkleri");
        s.colors = YeniDugmeRenkleri();
    }

    static void TamDoldur(RectTransform rt)
    {
        Undo.RecordObject(rt, "Doldur");
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static void SesIkonuEkle(Transform kart, string ad, Vector2 yer, Slider s, Sprite acik, Sprite kapali)
    {
        if (kart.Find(ad) != null || acik == null || s == null) return;
        var go = YeniUI(ad, kart);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = yer;
        rt.sizeDelta = new Vector2(62f, 62f);
        var img = go.AddComponent<Image>();
        img.sprite = acik; img.preserveAspect = true; img.raycastTarget = false;
        var si = go.AddComponent<SesIkonu>();
        var so = new SerializedObject(si);
        so.FindProperty("kaydirici").objectReferenceValue = s;
        so.FindProperty("acik").objectReferenceValue = acik;
        so.FindProperty("kapali").objectReferenceValue = kapali;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static void IkonuYenidenYerlestir(Transform dugme)
    {
        if (dugme == null) return;
        var ikon = dugme.Find("İkon") as RectTransform;
        if (ikon == null) return;
        var yazi = dugme.GetComponentInChildren<TextMeshProUGUI>(true);
        IkonYerlestir((RectTransform)dugme, ikon, yazi != null ? yazi.rectTransform : null);
    }

    // Eski konum/boyuttaysa yenisine taşır, düğmeyse 9-dilim ölçeğini yeni boya göre yeniden hesaplar.
    static bool Tasi(Transform ebeveyn, string ad, Vector2 eskiKonum, Vector2 eskiBoyut, Vector2 yeniKonum, Vector2 yeniBoyut, bool olcekGuncelle = true)
    {
        if (ebeveyn == null) return false;
        var t = ebeveyn.Find(ad) as RectTransform;
        if (t == null || !Yakin(t.anchoredPosition, eskiKonum) || !Yakin(t.sizeDelta, eskiBoyut)) return false;
        Undo.RecordObject(t, "Arayüz hizala");
        t.anchoredPosition = yeniKonum;
        t.sizeDelta = yeniBoyut;
        var img = t.GetComponent<Image>();
        if (olcekGuncelle && img != null && img.sprite != null && img.type == Image.Type.Sliced && img.sprite.border != Vector4.zero)
        {
            var kenar = img.sprite.border;
            Undo.RecordObject(img, "Arayüz hizala");
            img.pixelsPerUnitMultiplier = Mathf.Max(img.sprite.rect.height / yeniBoyut.y,
                (kenar.x + kenar.z) / (0.7f * yeniBoyut.x), (kenar.y + kenar.w) / (0.85f * yeniBoyut.y));
        }
        return true;
    }

    static void PanelAcilisEkle(Transform t)
    {
        if (t != null && t.GetComponent<PanelAcilis>() == null) Undo.AddComponent<PanelAcilis>(t.gameObject);
    }

    // Sağ üstte kare ‖ düğmesi: oyun akarken görünür (DuraklatMenusu gizler/gösterir).
    static void DuraklatDugmesiKur(GameObject kok, Sprite kare, Sprite ikon)
    {
        var dm = kok.GetComponent<DuraklatMenusu>();
        if (dm == null || kare == null) return;
        var var_ = kok.transform.Find("Duraklat Button");
        GameObject go;
        if (var_ == null)
        {
            go = YeniUI("Duraklat Button", kok.transform);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-30f, -24f);
            rt.sizeDelta = new Vector2(110f, 110f);
            var img = go.AddComponent<Image>();
            img.sprite = kare;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = Mathf.Max(kare.rect.height / 110f, (KareKenar.x + KareKenar.z) / 77f, (KareKenar.y + KareKenar.w) / 93f);
            var b = go.AddComponent<Button>();
            b.colors = YeniDugmeRenkleri();
            var irt = (RectTransform)YeniUI("İkon", go.transform).transform;
            irt.anchorMin = irt.anchorMax = irt.pivot = new Vector2(0.5f, 0.5f);
            irt.anchoredPosition = new Vector2(0f, 2f);
            irt.sizeDelta = new Vector2(58f, 58f);
            var ii = irt.gameObject.AddComponent<Image>();
            ii.sprite = ikon; ii.preserveAspect = true; ii.raycastTarget = false;
            var e = go.AddComponent<DugmeEfekti>();
            var so = new SerializedObject(e);
            so.FindProperty("ikon").objectReferenceValue = irt;
            so.FindProperty("ikonHareketi").enumValueIndex = (int)DugmeEfekti.IkonHareketi.Zipla;
            so.ApplyModifiedPropertiesWithoutUndo();
            go.SetActive(false);   // oyun başlayınca DuraklatMenusu açar
        }
        else go = var_.gameObject;
        AlanBagla(dm, "duraklatDugmesi", go);
        DugmeyeBagla(kok, "Duraklat Button", new UnityEngine.Events.UnityAction(dm.Duraklat));
    }

    static GameObject TamEkran(string ad, Transform ebeveyn)
    {
        var go = YeniUI(ad, ebeveyn);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return go;
    }

    // Ana düğme: turuncu, beyaz yazı. İkincil: krem, kahve yazı (ekranda tek turuncu düğme).
    static void MenuDugmesi(Transform ebeveyn, string ad, string metin, Vector2 konum, Vector2 boyut, bool ana, TMP_FontAsset fa, Material duz)
    {
        var dugme = YeniUI(ad, ebeveyn);
        var rt = (RectTransform)dugme.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = konum;
        rt.sizeDelta = boyut;
        var img = dugme.AddComponent<Image>();
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.color = ana ? new Color(0.96f, 0.62f, 0.22f) : new Color(1f, 0.97f, 0.9f);
        var btn = dugme.AddComponent<Button>();
        btn.colors = DugmeRenkleri();
        var t = KartYazisi(dugme.transform, "Text (TMP)", metin, Vector2.zero, boyut - new Vector2(30f, 14f), ana ? 58f : 44f, fa, duz);
        t.color = ana ? Color.white : new Color(0.45f, 0.25f, 0.12f);
    }

    static void Kaydirici(Transform ebeveyn, string ad, Vector2 konum)
    {
        var res = new DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
        };
        var go = DefaultControls.CreateSlider(res);
        Undo.RegisterCreatedObjectUndo(go, ad);
        go.name = ad;
        go.transform.SetParent(ebeveyn, false);
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = LayerMask.NameToLayer("UI");
        var rt = (RectTransform)go.transform;
        rt.anchoredPosition = konum;
        rt.sizeDelta = new Vector2(360f, 30f);
        var s = go.GetComponent<Slider>();
        s.minValue = 0f; s.maxValue = 1f; s.value = 1f;
        var turuncu = new Color(0.96f, 0.62f, 0.22f);
        var fill = go.transform.Find("Fill Area/Fill");
        if (fill != null) fill.GetComponent<Image>().color = turuncu;
        var handle = go.transform.Find("Handle Slide Area/Handle") as RectTransform;
        if (handle != null) { handle.GetComponent<Image>().color = new Color(0.85f, 0.45f, 0.12f); handle.sizeDelta = new Vector2(40f, 0f); }
        var bg = go.transform.Find("Background");
        if (bg != null) bg.GetComponent<Image>().color = new Color(0.85f, 0.8f, 0.72f);
    }

    static void KaydiriciBagla(Slider s, UnityEngine.Events.UnityAction<float> metot)
    {
        if (s.onValueChanged.GetPersistentEventCount() > 0) return;
        Undo.RecordObject(s, "On Value Changed");
        UnityEditor.Events.UnityEventTools.AddPersistentListener(s.onValueChanged, metot);
        EditorUtility.SetDirty(s);
    }

    // ---------------- Pist tasarımı (Claude, Muhammed'in isteğiyle) ----------------
    // Ayrı menü: "Sahneyi Kur" bunu çalıştırmaz. Basınca Seviye Sprite Şekli'nin spline'ını
    // aşağıdaki tasarımla değiştirir, Player'ı başa, feneri sona taşır. Ctrl+Z ile geri alınır.
    // Sürüm 2 (havada süzülme düzeltmesi): 15 birim/sn hızda Kerem, tepe yarıçapı
    // v²/(g·cosθ) ≈ 25 birimden küçük olan her tümsekte yerden kalkıyordu. Tümsekler ve büyük tepe
    // genişletildi; her noktanın eğimi ayrı verilip (Broken, aynı doğrultuda farklı uzunlukta tutamaç)
    // yumuşak geçiş sağlandı. Python kontrolü: Kerem sadece 4 rampa dudağında havalanıyor.
    // ~640 birim (bitişten sonra 80 birim düzlük). Akış: düz başlangıç → ısınma inişi → geniş tümsek → Rampa 1 → dinlenme →
    // büyük tepe → Rampa 2 → Rampa 3 → vadi → final rampası → bitiş düzlüğü.
    // Rampalar: ~3 sn havada (takla için), ~39–41 birim uçuş, iniş −25°..−30° yokuşa.
    struct PistNoktasi
    {
        public float x, y, lx, ly, rx, ry; public int mod;   // mod 0 = Linear (köşe), 2 = Broken (sol/sağ tutamaç ayrı)
        public PistNoktasi(float x, float y, float lx, float ly, float rx, float ry, int mod)
        { this.x = x; this.y = y; this.lx = lx; this.ly = ly; this.rx = rx; this.ry = ry; this.mod = mod; }
    }

    static readonly PistNoktasi[] PistTasarimi =
    {
        new PistNoktasi(-20f, 4f, -0.000f, -0.000f, 4.667f, 0.000f, 0),   // başlangıç (sol uç)
        new PistNoktasi(-6f, 4f, -4.667f, -0.000f, 8.667f, 0.000f, 2),   // düz başlangıç platformu
        new PistNoktasi(20f, -2.5f, -8.667f, 2.485f, 4.667f, -1.338f, 2),   // ısınma inişi
        new PistNoktasi(34f, -6.5f, -4.667f, 0.992f, 4.667f, -0.992f, 2),
        new PistNoktasi(48f, -7.5f, -4.667f, -0.000f, 5.333f, 0.000f, 2),   // geniş yumuşak tümsek
        new PistNoktasi(64f, -9f, -5.333f, 0.940f, 4.333f, -0.764f, 2),
        new PistNoktasi(77f, -11f, -4.333f, -0.000f, 2.333f, 0.000f, 2),   // rampa 1 yaklaşımı
        new PistNoktasi(84f, -10.5f, -2.333f, -0.582f, 1.667f, 0.416f, 2),
        new PistNoktasi(89f, -8.3f, -1.667f, -0.962f, 3.667f, 2.117f, 2),   // RAMPA 1 dudağı
        new PistNoktasi(100f, -12f, -3.667f, 1.481f, 9.333f, -3.771f, 2),
        new PistNoktasi(128f, -26f, -9.333f, 4.552f, 6.000f, -2.926f, 2),   // iniş yokuşu (iniş burada)
        new PistNoktasi(146f, -30f, -6.000f, 0.525f, 6.667f, -0.583f, 2),   // dinlenme
        new PistNoktasi(166f, -30.5f, -6.667f, -0.000f, 6.000f, 0.000f, 2),
        new PistNoktasi(184f, -28f, -6.000f, -1.275f, 5.333f, 1.134f, 2),
        new PistNoktasi(200f, -23f, -5.333f, -1.733f, 7.333f, 2.383f, 2),   // büyük tepe çıkışı
        new PistNoktasi(222f, -18.5f, -7.333f, -0.000f, 6.000f, 0.000f, 2),   // tepe (geniş)
        new PistNoktasi(240f, -21.5f, -6.000f, 1.496f, 6.000f, -1.496f, 2),
        new PistNoktasi(258f, -28f, -6.000f, 2.671f, 4.667f, -2.078f, 2),   // dik iniş
        new PistNoktasi(272f, -35.5f, -4.667f, 2.481f, 4.667f, -2.481f, 2),
        new PistNoktasi(286f, -40f, -4.667f, -0.000f, 1.667f, 0.000f, 2),   // vadi
        new PistNoktasi(291f, -39.3f, -1.667f, -0.542f, 1.333f, 0.433f, 2),
        new PistNoktasi(295f, -37.4f, -1.333f, -0.770f, 3.667f, 2.117f, 2),   // RAMPA 2 dudağı
        new PistNoktasi(306f, -41.5f, -3.667f, 1.481f, 10.000f, -4.040f, 2),
        new PistNoktasi(336f, -56.5f, -10.000f, 4.877f, 4.667f, -2.276f, 2),   // iniş yokuşu
        new PistNoktasi(350f, -59.5f, -4.667f, 0.326f, 2.667f, -0.186f, 2),
        new PistNoktasi(358f, -58.8f, -2.667f, -0.765f, 1.667f, 0.478f, 2),
        new PistNoktasi(363f, -56.4f, -1.667f, -0.962f, 3.667f, 2.117f, 2),   // RAMPA 3 dudağı
        new PistNoktasi(374f, -60f, -3.667f, 1.481f, 10.667f, -4.310f, 2),
        new PistNoktasi(406f, -75.5f, -10.667f, 5.202f, 5.000f, -2.439f, 2),   // iniş yokuşu
        new PistNoktasi(421f, -79.5f, -5.000f, -0.000f, 4.667f, 0.000f, 2),   // vadi
        new PistNoktasi(435f, -76.5f, -4.667f, -1.699f, 2.667f, 0.971f, 2),   // büyük rampa çıkışı
        new PistNoktasi(443f, -72f, -2.667f, -1.666f, 3.667f, 2.291f, 2),   // BÜYÜK RAMPA dudağı (final atlayışı)
        new PistNoktasi(454f, -75f, -3.667f, 1.481f, 12.000f, -4.848f, 2),
        new PistNoktasi(490f, -95f, -12.000f, 6.381f, 7.333f, -3.899f, 2),   // uzun iniş
        new PistNoktasi(512f, -99.5f, -7.333f, -0.000f, 36.000f, 0.000f, 2),
        new PistNoktasi(620f, -99.5f, -36.000f, -0.000f, 0.000f, 0.000f, 0),   // bitiş düzlüğü (sağ uç)
    };
    const float PistTabani = -130f;

    [MenuItem("Tepsi Kayağı/Pisti Büyüt (Claude tasarımı)", false, 20)]
    public static void PistiBuyut()
    {
        var go = GameObject.Find("Seviye Sprite Şekli");
        var ssc = go != null ? go.GetComponent<SpriteShapeController>() : null;
        if (ssc == null) { Debug.LogWarning("[Tepsi Kayağı] Önce 'Sahneyi Kur'a bas."); return; }

        Undo.RecordObject(ssc, "Pisti Büyüt");
        var sp = ssc.spline;
        sp.Clear();
        sp.isOpenEnded = false;
        int i = 0;
        foreach (var p in PistTasarimi)
        {
            sp.InsertPointAt(i, new Vector3(p.x, p.y, 0f));
            if (p.mod == 0) sp.SetTangentMode(i, ShapeTangentMode.Linear);
            else
            {
                sp.SetTangentMode(i, ShapeTangentMode.Broken);
                sp.SetLeftTangent(i, new Vector3(p.lx, p.ly, 0f));
                sp.SetRightTangent(i, new Vector3(p.rx, p.ry, 0f));
            }
            i++;
        }
        var son = PistTasarimi[PistTasarimi.Length - 1];
        var ilk = PistTasarimi[0];
        sp.InsertPointAt(i++, new Vector3(son.x, PistTabani, 0f));
        sp.InsertPointAt(i++, new Vector3(ilk.x, PistTabani, 0f));
        ssc.RefreshSpriteShape();
        EditorUtility.SetDirty(ssc);
        DolguHesabiDuzelt();

        // Kerem başlangıç düzlüğüne (tepsi karın biraz üstünde, düşüp oturur)
        var player = GameObject.Find("Player");
        if (player != null)
        {
            Undo.RecordObject(player.transform, "Player başa");
            player.transform.position = go.transform.TransformPoint(new Vector3(ilk.x + 5f, ilk.y + 2.7f, 0f));
            player.transform.rotation = Quaternion.identity;
        }

        // Fener bitiş düzlüğünün sonuna
        var fener = GameObject.Find("Bitiş Çizgisi");
        if (fener != null)
        {
            var sr = fener.GetComponent<SpriteRenderer>();
            float yariBoy = sr != null && sr.sprite != null ? sr.sprite.bounds.extents.y : 2.7f;
            Undo.RecordObject(fener.transform, "Fener sona");
            // Fenerden sonra ~80 birim düzlük: kazanınca Kerem 1 sn (restartDelay) daha kayıp yavaşça
            // gider, pistin ucundan uçurumdan düşmez (düşünce kaybetmiş gibi görünüyordu).
            fener.transform.position = go.transform.TransformPoint(new Vector3(son.x - 80f, son.y + 0.4f + yariBoy, 0f));
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Tepsi Kayağı] Pist (sürüm 2) kuruldu: ~580 birim, 4 rampa, tümseklerde havalanma yok. Beğenmezsen Ctrl+Z.");
    }
}
