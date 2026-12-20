namespace MaviAtlas.Models;

public class Duyuru
{
    public int Id { get; set; }
    public string DuyuruTuru { get; set; } = "genel";
    public string Baslik { get; set; } = "";
    public string Icerik { get; set; } = "";
    public long OlusturulmaUnixMilli { get; set; }
}