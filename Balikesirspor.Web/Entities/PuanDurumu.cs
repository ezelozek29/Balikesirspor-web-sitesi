namespace Balikesirspor.Web.Entities;

public class PuanDurumu
{
    public int Id { get; set; }

    // N-1: Puan tablosundaki her satir bir takima aittir.
    // Takim ADI burada TEKRARLANMAZ -> normalizasyon.
    public int TakimId { get; set; }
    public Takim Takim { get; set; } = null!;

    public string Sezon { get; set; } = null!;
    public string? Grup { get; set; }

    public int OynananMac { get; set; }
    public int Galibiyet { get; set; }
    public int Beraberlik { get; set; }
    public int Maglubiyet { get; set; }
    public int AtilanGol { get; set; }
    public int YenilenGol { get; set; }

    // DB'de COMPUTED COLUMN olarak tanimli.
    // EF Core bunlari SADECE OKUR, INSERT/UPDATE'e dahil etmez.
    public int Averaj { get; private set; }
    public int Puan { get; private set; }
}
