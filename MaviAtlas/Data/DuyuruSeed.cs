using MaviAtlas.Models;

namespace MaviAtlas.Data;

public static class DuyuruSeed
{
    public static void Tohumla(MaviAtlasContext db)
    {
        var basliklar = db.Duyurular.Select(d => d.Baslik).ToHashSet();
        var eksik = Liste().Where(d => !basliklar.Contains(d.Baslik)).ToList();

        if (eksik.Count > 0)
        {
            db.Duyurular.AddRange(eksik);
            db.SaveChanges();
        }
    }

    private static long Zaman(int yil, int ay, int gun) =>
        new DateTimeOffset(yil, ay, gun, 12, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();

    private static List<Duyuru> Liste() => new()
    {
        new Duyuru {
            DuyuruTuru = "canli",
            Baslik = "Pasifik'in dibinde 24 yeni kabuklu türü bulundu",
            Icerik = "Açık erişimli ZooKeys dergisinin özel sayısında, Pasifik'teki Clarion-Clipperton Bölgesi'nden 24 yeni derin deniz amfipod türü ve nadir bir yeni üstfamilya tanıtıldı. Makale 24 Mart 2026'da yayımlandı. Kaynak: ZooKeys 1274, DOI 10.3897/zookeys.1274.176711.",
            OlusturulmaUnixMilli = Zaman(2026, 3, 24) },

        new Duyuru {
            DuyuruTuru = "canli",
            Baslik = "Alaska'da 9 yeni sünger türü",
            Icerik = "Bilim insanları Alaska'nın deniz tabanında daha önce bilinmeyen dokuz sünger türü belirledi, biri de bilinmeyen yepyeni bir cinse ait. Buluşlar Zootaxa dergisinde iki ayrı çalışmada yayımlandı. Kataloğumuzdaki banyo süngerinin akrabaları.",
            OlusturulmaUnixMilli = Zaman(2026, 10, 9) },

        new Duyuru {
            DuyuruTuru = "genel",
            Baslik = "Okyanus Sayımı: bir yılda 1.121 yeni tür",
            Icerik = "Nippon Foundation-Nekton Ocean Census'a göre, dünya okyanuslarında tek bir yılda 1.121 yeni deniz türü keşfedildi. Bu sayı, yıllık tür tespitlerinde yüzde 54'lük bir artış demek. Haber 19 Mayıs 2026'da duyuruldu.",
            OlusturulmaUnixMilli = Zaman(2026, 5, 19) }
    };
}