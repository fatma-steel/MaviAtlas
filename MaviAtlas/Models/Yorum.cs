namespace MaviAtlas.Models;

public class Yorum
{
    public int Id { get; set; }
    public int TurId { get; set; }
    public Tur? Tur { get; set; }

    public string KullaniciUuid { get; set; } = "";
    public string KullaniciAdi { get; set; } = "";
    public string Icerik { get; set; } = "";
    public long OlusturulmaUnixMilli { get; set; }
}