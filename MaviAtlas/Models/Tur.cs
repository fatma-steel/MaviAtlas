namespace MaviAtlas.Models;

public class Tur
{
    public int Id { get; set; }
    public string TurkceAd { get; set; } = "";
    public string BilimselAd { get; set; } = "";
    public string Grup { get; set; } = "";
    public string YasamAlani { get; set; } = "";
    public string Govde { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public string FotoKaynak { get; set; } = ""; 
    
    public List<Yorum> Yorumlar { get; set; } = new();
}

