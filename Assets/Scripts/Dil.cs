// ============================================================================
// Muhtar Bey: Tepsi Kayağı · Dil.cs
// Mekanik: Basit dil sistemi: her yazının anahtarı var, Dil.Al() seçili dildeki metni verir, seçim
//          kaydedilir.
// Neden:   Kurs (Snow Surfer) üstüne bizim ekimiz: tek bir sözlükle Türkçe / İngilizce desteği;
//          yeni yazı = yeni satır.
// ============================================================================

using System;
using System.Collections.Generic;
using UnityEngine;

// Bizim ek 10: basit dil sistemi (Türkçe / English). Her yazının bir anahtarı var, Al("anahtar")
// seçili dildeki metni verir. {0}, {1} = sonradan doldurulan sayılar (string.Format).
// static class: sahnede objesi yok, her yerden Dil.Al(...) diye çağrılır. Seçim PlayerPrefs'te kalır.
// Yeni yazı eklemek için aşağıdaki sözlüğe bir satır eklemen yeter.
public static class Dil
{
    static readonly Dictionary<string, string[]> sozluk = new Dictionary<string, string[]>
    {
        //  anahtar                Türkçe                          English
        { "oyna",              new[] { "Oyna",                      "Play" } },
        { "ayarlar",           new[] { "Ayarlar",                   "Settings" } },
        { "cikis",             new[] { "Çıkış",                     "Quit" } },
        { "efekt_sesi",        new[] { "Efekt sesi",                "Effects" } },
        { "ortam_sesi",        new[] { "Ortam sesi",                "Ambience" } },
        { "dil",               new[] { "Dil",                       "Language" } },
        { "muzik",             new[] { "Müzik",                     "Music" } },
        { "dondur",            new[] { "Döndür",                    "Rotate" } },
        { "hizlan",            new[] { "Hızlan",                    "Boost" } },
        { "zipla",             new[] { "Zıpla",                     "Jump" } },
        { "duraklat",          new[] { "Duraklat",                  "Pause" } },
        { "sifirla",           new[] { "En iyiyi sıfırla",          "Reset best" } },
        { "emin_misin",        new[] { "Emin misin?",               "Are you sure?" } },
        { "sifirlandi",        new[] { "Sıfırlandı!",               "Reset!" } },
        { "geri",              new[] { "Geri",                      "Back" } },
        { "duraklatildi",      new[] { "Duraklatıldı",              "Paused" } },
        { "devam",             new[] { "Devam",                     "Resume" } },
        { "yeniden_basla",     new[] { "Yeniden başla",             "Restart" } },
        { "ana_menu",          new[] { "Ana menü",                  "Main menu" } },
        { "karakter_sec",      new[] { "Karakterini Seç",           "Choose Your Character" } },
        { "kerem_aciklama",    new[] { "Çevik · hızlı döner",       "Nimble · quick flips" } },
        { "muhtar_aciklama",   new[] { "Hızlı kayar · takla 150",   "Fast slider · flip 150" } },
        { "tekrar_oyna",       new[] { "Tekrar Oyna",               "Play Again" } },
        { "karakter_degistir", new[] { "Karakter Değiştir",         "Change Character" } },
        { "yeni_rekor",        new[] { "Yeni rekor!",               "New record!" } },
        // Kodun doldurduğu yazılar
        { "puan",              new[] { "Puan: {0}",                 "Score: {0}" } },
        { "puan_bitis",        new[] { "Puan: {0}  (bitiş +{1})",   "Score: {0}  (finish +{1})" } },
        { "en_iyi",            new[] { "En iyi: {0}",               "Best: {0}" } },
        { "kazandin",          new[] { "İskeleye vardın!",          "You reached the pier!" } },
        { "kaybettin",         new[] { "Kara gömüldün!",            "Buried in snow!" } },
        { "temiz_inis",        new[] { "Temiz iniş +{0}",           "Clean landing +{0}" } },
        { "zipla_ipucu",       new[] { "Space: zıpla!",             "Space: jump!" } },
        { "kar_yigini",        new[] { "Puf! Kar yığını",           "Poof! Snow pile" } },
        { "salep_guc",         new[] { "Salep! Hız {0} sn",         "Salep! Speed {0}s" } },
        { "simit_guc",         new[] { "Simit! Hızlı dönüş {0} sn", "Simit! Fast spins {0}s" } },
    };

    // Kurulum aracı için: eski Türkçe metinden anahtarı bulur (bazı yazıların eski hâlleri de var)
    static readonly Dictionary<string, string> eskiMetinler = new Dictionary<string, string>
    {
        { "Hızlı kayar · takla 150 puan", "muhtar_aciklama" },
    };

    public static event Action Degisti;   // dil değişince yazılar kendini yeniler

    static int secili = -1;   // 0 = tr, 1 = en, -1 = henüz okunmadı

    static int Secili
    {
        get
        {
            if (secili < 0)
            {
                string kayit = PlayerPrefs.GetString("Dil", "");
                if (kayit == "") kayit = Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en";
                secili = kayit == "en" ? 1 : 0;
            }
            return secili;
        }
    }

    public static string Kod => Secili == 1 ? "en" : "tr";

    public static void Ayarla(string kod)
    {
        int yeni = kod == "en" ? 1 : 0;
        if (yeni == Secili) return;
        secili = yeni;
        PlayerPrefs.SetString("Dil", kod);
        PlayerPrefs.Save();
        Degisti?.Invoke();
    }

    public static string Al(string anahtar)
    {
        return sozluk.TryGetValue(anahtar, out var m) ? m[Secili] : anahtar;
    }

    public static string Al(string anahtar, params object[] degerler)
    {
        return string.Format(Al(anahtar), degerler);
    }

    public static string AnahtarBul(string turkce)
    {
        foreach (var c in sozluk)
        {
            if (c.Key == "kazandin" || c.Key == "kaybettin") continue;   // bunları kod yazar (SonucEkrani)
            if (c.Value[0] == turkce && !c.Value[0].Contains("{")) return c.Key;
        }
        return eskiMetinler.TryGetValue(turkce, out var a) ? a : null;
    }
}
