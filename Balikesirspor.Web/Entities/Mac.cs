namespace Balikesirspor.Web.Entities;

public class Mac
{
    public int Id { get; set; }

    public int EvSahibiId { get; set; }
    public Takim EvSahibi { get; set; } = null!;

    public int DeplasmanId { get; set; }
    public Takim Deplasman { get; set; } = null!;

    public DateTime Tarih { get; set; }
    public string? Stadyum { get; set; }
    public int? Hafta { get; set; }
    public int? EvSkor { get; set; }
    public int? DeplasmanSkor { get; set; }
    public bool Oynandi { get; set; }

    public string SkorMetni => Oynandi && EvSkor.HasValue && DeplasmanSkor.HasValue
        ? $"{EvSkor} - {DeplasmanSkor}"
        : "-";

    /// <summary>
    /// TFF maç saatlerini hafta hafta açıklar. Saat girilmemiş kayıtlarda
    /// Tarih'in saat kısmı 00:00 kalır — uydurma saat göstermemek için
    /// site bu durumda "—" yazar.
    /// </summary>
    public bool SaatBelli => Tarih.TimeOfDay != TimeSpan.Zero;
    public string SaatMetni => SaatBelli ? Tarih.ToString("HH:mm") : "—";
}
