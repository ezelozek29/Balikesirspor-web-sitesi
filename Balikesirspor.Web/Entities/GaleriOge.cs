namespace Balikesirspor.Web.Entities;

public enum GaleriTuru : byte
{
    Foto = 0,
    Video = 1
}

public class GaleriOge
{
    public int Id { get; set; }
    public string? Baslik { get; set; }
    public string DosyaUrl { get; set; } = null!;
    public string? KapakUrl { get; set; }        // video onizleme gorseli
    public GaleriTuru Tur { get; set; }
    public int SiraNo { get; set; }
    public DateTime EklenmeTarihi { get; set; }
}
