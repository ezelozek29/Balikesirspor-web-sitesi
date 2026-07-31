namespace Balikesirspor.Web.Entities;

public class Haber
{
    public int Id { get; set; }
    public string Baslik { get; set; } = null!;
    public string? Ozet { get; set; }
    public string Icerik { get; set; } = null!;
    public string? ResimUrl { get; set; }
    public DateTime YayinTarihi { get; set; }
    public bool Aktif { get; set; }

    // N-1: Bir haber tek kategoriye ait
    public int KategoriId { get; set; }                 // Foreign Key
    public HaberKategori Kategori { get; set; } = null!; // Navigation Property
}
