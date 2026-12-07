using MaviAtlas.Models;

namespace MaviAtlas.Data;

/// <summary>
/// Başlangıç tür verisi. Açılışta eksik olan türler (BilimselAd'a göre) veritabanına eklenir;
/// var olan kayıtlar ve veritabanı dosyası olduğu gibi kalır, silip yeniden oluşturmak gerekmez.
/// Yeni tür eklemek için listenin sonuna bir satır eklemek yeterli (Id: bir sonraki sayı).
/// </summary>
public static class TurSeed
{
    public static void Tohumla(MaviAtlasContext db)
    {
        var liste = Liste();
        var mevcut = db.Turler.ToList();
        var adlar = mevcut.Select(t => t.BilimselAd).ToHashSet();

        // Veritabanında olmayan türleri ekle
        var eksik = liste.Where(t => !adlar.Contains(t.BilimselAd)).ToList();
        if (eksik.Count > 0)
            db.Turler.AddRange(eksik);

        // Var olan türlerde fotoğraf kaynağı boşsa, buradaki değerle doldur
        foreach (var t in mevcut.Where(t => string.IsNullOrEmpty(t.FotoKaynak)))
        {
            var kaynak = liste.FirstOrDefault(x => x.BilimselAd == t.BilimselAd)?.FotoKaynak;
            if (!string.IsNullOrEmpty(kaynak))
                t.FotoKaynak = kaynak;
        }

        db.SaveChanges();
    }

    private static List<Tur> Liste() => new()
    {
new Tur { Id = 1, TurkceAd = "Ahtapot", BilimselAd = "Octopus vulgaris", Grup = "Yumuşakça", YasamAlani = "Kayalık kıyı", Govde = "Yumuşak",
              Aciklama = "Ahtapot (Octopus vulgaris), kafadanbacaklılar grubundan, kemiği olmayan yumuşak vücutlu bir omurgasızdır. Üzerinde vantuzlar bulunan sekiz kolu vardır. Kayalık kıyılarda kovuklara sığınarak yaşar; tehlike anında mürekkep salar ve rengini değiştirerek çevresine uyum sağlayabilir.",
              FotoKaynak = "Diego Delso, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons " },

    new Tur { Id = 2, TurkceAd = "Çipura", BilimselAd = "Sparus aurata", Grup = "Balık",  YasamAlani = "Kumluk ve deniz çayırı", Govde = "Pullu", 
              Aciklama = "Çipura (Sparus aurata), Akdeniz ve Doğu Atlantik'te yaşayan, gümüşi renkli ve yüksek gövdeli bir balıktır. Gözlerinin arasında altın renkli bir bant bulunur. Kumluk ve deniz çayırı bölgelerinde yaşar, güçlü çenesiyle kabuklu canlıları kırarak beslenir.",
              FotoKaynak = "Roberto Pillon, CC BY 3.0 (https://creativecommons.org/licenses/by/3.0), via Wikimedia Commons" },

    new Tur { Id = 3, TurkceAd = "Barbunya", BilimselAd = "Mullus barbatus", Grup = "Balık", YasamAlani = "Kumlu ve çamurlu dip",  Govde = "Pullu",
              Aciklama = "Barbunya (Mullus barbatus), kırmızımsı pembe renkli, çenesinin altında iki tane sensör sakalı bulunan küçük bir balıktır. Kumlu ve çamurlu diplerde yaşar; sakallarıyla dibi yoklayarak küçük kabuklu ve solucan türü canlıları bulup yer.",
              FotoKaynak = "jujurenoult, CC BY 4.0 (https://creativecommons.org/licenses/by/4.0), via Wikimedia Commons" },

    new Tur { Id = 4, TurkceAd = "Deniz kestanesi", BilimselAd = "Paracentrotus lividus", Grup = "Derisidikenli", YasamAlani = "Kayalık kıyı", Govde = "Dikenli", 
              Aciklama = "Deniz kestanesi (Paracentrotus lividus), derisidikenliler grubundan, küre biçimli ve uzun dikenlerle kaplı bir omurgasızdır. Kayalık kıyılarda yaşar. Ağzındaki sert, dişli yapıyla kayalıklardaki yosunları kazıyarak beslenir.",
              FotoKaynak = "Diego Delso, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },

    new Tur { Id = 5, TurkceAd = "Orfoz", BilimselAd = "Epinephelus marginatus", Grup = "Balık", YasamAlani = "Kayalık ve mağara", Govde = "Pullu",
              Aciklama = "Orfoz (Epinephelus marginatus), iri ve güçlü yapılı, geniş ağızlı bir kayalık balığıdır. Kayalıkların kovuklarında ve mağaralarında genellikle tek başına yaşar. Yavaş büyür ve uzun ömürlüdür.",
              FotoKaynak = "Diego Delso, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },

    new Tur { Id = 6, TurkceAd = "Mürekkep balığı", BilimselAd = "Sepia officinalis", Grup = "Yumuşakça", YasamAlani = "Kumlu ve çamurlu dip", Govde = "Yumuşak", 
              Aciklama = "Mürekkep balığı (Sepia officinalis), kafadanbacaklılar grubundan, yassı ve oval gövdeli bir yumuşakçadır. Vücudunun içinde sübye adı verilen kireçli bir iç iskelet taşır; sekiz kolu ve iki uzun dokunacı vardır. Kumlu ve çamurlu diplerde yaşar, rengini ve desenini hızla değiştirerek çevresine karışabilir.",
              FotoKaynak = "Diego Delso, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },

    new Tur { Id = 7, TurkceAd = "Kalamar", BilimselAd = "Loligo vulgaris", Grup = "Yumuşakça", YasamAlani = "Açık su", Govde = "Yumuşak", 
              Aciklama = "Kalamar (Loligo vulgaris), kafadanbacaklılar grubundan, torpido biçimli uzun gövdeli bir yumuşakçadır. Gövdenin arka kısmında baklava biçimli yüzgeçleri, başında ise vantuzlu sekiz kolu ve avı yakalamaya yarayan iki uzun dokunacı vardır. Kıyıya yakın sularda yaşar, balık ve kabuklularla beslenir; tehlike anında mürekkep salar ve rengini hızla değiştirebilir.",
              FotoKaynak = "marsupium photography, CC BY-SA 2.0 (https://creativecommons.org/licenses/by-sa/2.0), via Wikimedia Commons" },

    new Tur { Id = 8, TurkceAd = "Levrek", BilimselAd = "Dicentrarchus labrax", Grup = "Balık", YasamAlani = "Kıyı ve lagün", Govde = "Pullu",
              Aciklama = "Levrek (Dicentrarchus labrax), gümüşi renkli, uzun gövdeli ve iki ayrı sırt yüzgeci olan yırtıcı bir balıktır. Kıyı sularında, lagünlerde ve nehir ağızlarında yaşar. Küçük balıklar ve kabuklularla beslenir.",
              FotoKaynak = "Julien Renoult, CC BY 4.0 (https://creativecommons.org/licenses/by/4.0), via Wikimedia Commons" },

    new Tur { Id = 9,TurkceAd = "Kefal", BilimselAd = "Mugil cephalus", Grup = "Balık", YasamAlani = "Kıyı ve lagün", Govde = "Pullu",
              Aciklama = "Kefal (Mugil cephalus), silindirik gövdeli, gümüşi renkli ve başı yassı bir balıktır. Kıyı sularında, lagünlerde ve nehir ağızlarında sürüler halinde yaşar. Deniz dibindeki yosun ve organik artıklarla beslenir.",
              FotoKaynak = "Diego Delso, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" }, 

    new Tur { Id = 10, TurkceAd = "Dikenli denizyıldızı", BilimselAd = "Marthasterias glacialis", Grup = "Derisidikenli", YasamAlani = "Kayalık kıyı", Govde = "Dikenli",
              Aciklama = "Dikenli denizyıldızı (Marthasterias glacialis), beş kollu ve kolları boyunca sıralı dikenlerle kaplı bir derisidikenlidir. Kayalık zeminlerde yaşar. Midye gibi çift kabuklu canlılarla beslenen bir avcıdır.",
              FotoKaynak = "Diego Delso, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },

    new Tur { Id = 11, TurkceAd = "Yeşil deniz anemonu", BilimselAd = "Anemonia viridis", Grup = "Mercan ve anemon", YasamAlani = "Kayalık sığ sular", Govde = "Yumuşak",
              Aciklama = "Yeşil deniz anemonu (Anemonia viridis), uzun ve dalgalanan dokunaçları olan yumuşak vücutlu bir omurgasızdır. Dokunaçları yeşilimsi renklidir ve uçları mor olabilir. Sığ ve kayalık sularda yaşar, dokunaçlarındaki batıcı hücrelerle avını yakalar.",
              FotoKaynak = "Lamiot, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },

    new Tur { Id = 12, TurkceAd = "Midye", BilimselAd = "Mytilus galloprovincialis", Grup = "Yumuşakça", YasamAlani = "Kayalık kıyı", Govde = "Sert kabuklu",
              Aciklama = "Midye (Mytilus galloprovincialis), koyu mavi-siyah renkli çift kabuğu olan bir yumuşakçadır. Kayalıklara bisüs adı verilen ipliklerle tutunur ve kalabalık yataklar oluşturur. Suyu süzerek beslenir.",
              FotoKaynak = "Andrew Butko, CC BY-SA 3.0 (https://creativecommons.org/licenses/by-sa/3.0), via Wikimedia Commons" },

    new Tur { Id = 13, TurkceAd = "Caretta", BilimselAd = "Caretta caretta", Grup = "Sürüngen", YasamAlani = "Açık deniz ve kumlu plaj", Govde = "Sert kabuklu",
              Aciklama = "Caretta (Caretta caretta), iri başlı ve kırmızımsı kahverengi kabuklu bir deniz kaplumbağasıdır. Akdeniz'de Türkiye kıyıları dahil birçok kumlu plajda yuva yapar. Yengeç, yumuşakça ve denizanası gibi canlılarla beslenir.",
              FotoKaynak = "Brian Gratwicke, CC BY 2.0 (https://creativecommons.org/licenses/by/2.0), via Wikimedia Commons" },

    new Tur { Id = 14, TurkceAd = "Akdeniz foku", BilimselAd = "Monachus monachus", Grup = "Memeli", YasamAlani = "Mağaralı kayalık kıyı", Govde = "Kürklü",
              Aciklama = "Akdeniz foku (Monachus monachus), koyu kahverengi ya da gri tüylü, karnı daha açık renkli bir deniz memelisidir. Dinlenmek ve yavrulamak için deniz mağaralarını kullanır. Dünyanın en nadir fok türlerinden biri olarak bilinir.",
              FotoKaynak = "Marinko Babić, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },

    new Tur { Id = 15, TurkceAd = "Şişe burunlu yunus", BilimselAd = "Tursiops truncatus", Grup = "Memeli", YasamAlani = "Açık deniz ve kıyı suları", Govde = "Pürüzsüz deri",
              Aciklama = "Şişe burunlu yunus (Tursiops truncatus), kısa ve kalın bir burnu olan, gri renkli bir deniz memelisidir. Gruplar halinde yaşar, balıklarla beslenir ve yönünü ses dalgalarıyla bulur. Havayı başının üstündeki solunum deliğinden alır.",
              FotoKaynak = "Giles Laurent, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },
    new Tur { Id = 16, TurkceAd = "Mavi yengeç", BilimselAd = "Callinectes sapidus", Grup = "Kabuklu", YasamAlani = "Kıyı ve lagün", Govde = "Sert kabuklu",
              Aciklama = "Mavi yengeç (Callinectes sapidus), anavatanı Atlantik'in batı kıyıları olan, Akdeniz'e sonradan yerleşmiş istilacı bir yengeçtir. Kabuğu mavimsi yeşil, kıskaçları mavi tonludur; son çift bacağı yüzmeye yarayan kürek biçimindedir. Kıyı sularında, lagünlerde ve nehir ağızlarında yaşar, yumuşakçalar, küçük balıklar ve kabuklularla beslenir.",
              FotoKaynak = "The Children's Museum of Indianapolis, CC BY-SA 3.0 (https://creativecommons.org/licenses/by-sa/3.0), via Wikimedia Commons" },
    new Tur { Id = 17, TurkceAd = "Mor denizanası", BilimselAd = "Pelagia noctiluca", Grup = "Denizanası", YasamAlani = "Açık su", Govde = "Yumuşak",
              Aciklama = "Mor denizanası (Pelagia noctiluca), pembe-mor renkli, çan biçimli ve jelimsi vücutlu bir denizanasıdır. Dokunaçlarındaki batıcı hücreler acı verici yanıklara yol açabilir. Açık sularda yaşar, bazı dönemlerde rüzgârla kıyıya sürüklenir. Karanlıkta ışık saçabilir (biyolüminesans).",
              FotoKaynak = "Hans Hillewaert, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },
    new Tur { Id = 18, TurkceAd = "Lüfer", BilimselAd = "Pomatomus saltatrix", Grup = "Balık", YasamAlani = "Açık su", Govde = "Pullu",
              Aciklama = "Lüfer (Pomatomus saltatrix), gümüşi mavi renkli, kuvvetli ve keskin dişli yırtıcı bir balıktır. Sürüler halinde dolaşır, küçük balıklarla beslenir. Karadeniz, Marmara ve Ege arasında göç ettiği bilinir.",
              FotoKaynak = "Conway Hawn, CC BY 4.0 (https://creativecommons.org/licenses/by/4.0), via Wikimedia Commons" },
    new Tur { Id = 19, TurkceAd = "Hamsi", BilimselAd = "Engraulis encrasicolus", Grup = "Balık", YasamAlani = "Açık su", Govde = "Pullu",
              Aciklama = "Hamsi (Engraulis encrasicolus), sırtı mavimsi yeşil, karnı gümüşi renkli küçük bir balıktır. Çok büyük sürüler oluşturur ve plankton ile beslenir. Karadeniz'de en çok avlanan türlerden biridir.",
              FotoKaynak = "duarte, CC BY 4.0 (https://creativecommons.org/licenses/by/4.0), via Wikimedia Commons" },
    new Tur { Id = 20, TurkceAd = "Dikenli vatoz", BilimselAd = "Dasyatis pastinaca", Grup = "Balık", YasamAlani = "Kumlu ve çamurlu dip", Govde = "Pürüzsüz deri",
              Aciklama = "Dikenli vatoz (Dasyatis pastinaca), yassı ve baklava biçimli gövdeli, ince kuyruklu bir balıktır. Kuyruğunda zehirli, tırtıklı bir diken taşır. Kumlu ve çamurlu diplerde kendini kuma gömerek saklanır; kabuklular ve yumuşakçalarla beslenir.",
              FotoKaynak = "Florin Dumitrescu, kamu malı (public domain), via Wikimedia Commons" },
    new Tur { Id = 21, TurkceAd = "Aslan balığı", BilimselAd = "Pterois miles", Grup = "Balık", YasamAlani = "Kayalık ve mağara", Govde = "Dikenli",
              Aciklama = "Aslan balığı (Pterois miles), kırmızımsı kahverengi çizgili gövdesi ve yelpaze gibi açılan uzun yüzgeçleriyle tanınır. Sırt yüzgecindeki dikenler zehirlidir. Kızıldeniz kökenlidir, Süveyş Kanalı yoluyla Akdeniz'e geçmiş ve Türkiye'nin güney kıyılarında da görülmeye başlanmıştır. Kayalık ve mağaralı bölgelerde yaşar.",
              FotoKaynak = "Vasilis Andreou, CC BY-SA 4.0 (https://creativecommons.org/licenses/by-sa/4.0), via Wikimedia Commons" },
    new Tur { Id = 22, TurkceAd = "Banyo süngeri", BilimselAd = "Spongia officinalis", Grup = "Sünger", YasamAlani = "Kayalık kıyı", Govde = "Yumuşak",
              Aciklama = "Banyo süngeri (Spongia officinalis), yumuşak ve esnek iskeletiyle tanınan bir süngerdir. Kayalık zeminlere tutunur, suyu süzerek beslenir. Esnek iskeleti eskiden banyo süngeri olarak kullanılmıştır.",
              FotoKaynak = "H. Zell, CC BY-SA 3.0 (https://creativecommons.org/licenses/by-sa/3.0), via Wikimedia Commons" }
    };
}
