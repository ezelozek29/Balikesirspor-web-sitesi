namespace Balikesirspor.Web.Entities;

/// <summary>Admin panelinden guncellenen serbest metin sayfalari (Hakkimizda vb.)</summary>
public class Sayfa
{
    public int Id { get; set; }
    public string Slug { get; set; } = null!;          // "hakkimizda"
    public string Baslik { get; set; } = null!;
    public string Icerik { get; set; } = null!;
    public DateTime GuncellemeTarihi { get; set; }
}
