namespace Balikesirspor.Web.Entities;

public class Pozisyon
{
    public int Id { get; set; }
    public string Ad { get; set; } = null!;   // Kaleci / Defans / Orta Saha / Forvet
    public int SiraNo { get; set; }

    public ICollection<Oyuncu> Oyuncular { get; set; } = new List<Oyuncu>();
}
