namespace Balikesirspor.Web.Entities;

public class TeknikEkipUyesi
{
    public int Id { get; set; }
    public string Ad { get; set; } = null!;
    public string Soyad { get; set; } = null!;
    public string Gorev { get; set; } = null!;   // Teknik Direktor, Yardimci Antrenor...
    public string? FotoUrl { get; set; }
    public int SiraNo { get; set; }
    public bool Aktif { get; set; }

    public string TamAd => $"{Ad} {Soyad}";
}
