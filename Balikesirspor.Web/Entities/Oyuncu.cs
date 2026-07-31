namespace Balikesirspor.Web.Entities;

public class Oyuncu
{
    public int Id { get; set; }
    public string Ad { get; set; } = null!;
    public string Soyad { get; set; } = null!;
    public int? FormaNo { get; set; }
    public DateTime? DogumTarihi { get; set; }
    public string? Uyruk { get; set; }
    public string? FotoUrl { get; set; }
    public bool Aktif { get; set; }

    public int PozisyonId { get; set; }
    public Pozisyon Pozisyon { get; set; } = null!;

    // Hesaplanan alanlar - DB'de sutun DEGIL (bkz. DbContext: Ignore)
    public string TamAd => $"{Ad} {Soyad}";
    public int? Yas => DogumTarihi.HasValue
        ? (int)((DateTime.Today - DogumTarihi.Value).TotalDays / 365.2425)
        : (int?)null;
}
