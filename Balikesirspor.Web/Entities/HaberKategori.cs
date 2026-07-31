namespace Balikesirspor.Web.Entities;

public class HaberKategori
{
    public int Id { get; set; }
    public string Ad { get; set; } = null!;

    // 1-N: Bir kategoride cok haber
    public ICollection<Haber> Haberler { get; set; } = new List<Haber>();
}
