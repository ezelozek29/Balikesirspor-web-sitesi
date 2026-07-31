namespace Balikesirspor.Web.Entities;

public class Takim
{
    public int Id { get; set; }
    public string Ad { get; set; } = null!;
    public string? LogoUrl { get; set; }

    // AYNI tabloya iki ayri iliski oldugu icin iki ayri koleksiyon gerekir.
    // EF Core bunlari otomatik eslestiremez -> DbContext'te Fluent API ile tanimlanir.
    public ICollection<Mac> EvSahibiMaclari { get; set; } = new List<Mac>();
    public ICollection<Mac> DeplasmanMaclari { get; set; } = new List<Mac>();

    // 1-N: bir takimin her sezon icin bir puan durumu satiri olur
    public ICollection<PuanDurumu> PuanDurumlari { get; set; } = new List<PuanDurumu>();
}
