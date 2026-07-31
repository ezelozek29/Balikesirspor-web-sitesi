using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Models;

/// <summary>
/// Tek sayfalık anasayfanın ihtiyaç duyduğu TÜM verileri taşıyan ViewModel.
/// Entity'leri doğrudan View'a göndermek yerine bunu kullanıyoruz:
/// bir View yalnızca BİR @model alabilir, bizim ise 9 farklı veri kümemiz var.
/// </summary>
public class AnasayfaViewModel
{
    public Sayfa? Kulup { get; set; }
    public Sayfa? Hakkimizda { get; set; }
    public Sayfa? IletisimBilgi { get; set; }

    public List<Oyuncu> Kadro { get; set; } = new();
    public List<TeknikEkipUyesi> TeknikEkip { get; set; } = new();

    public List<Mac> GelecekMaclar { get; set; } = new();
    public List<Mac> SonSonuclar { get; set; } = new();

    public List<PuanDurumu> PuanTablosu { get; set; } = new();
    public string? Sezon { get; set; }

    public List<Haber> SonHaberler { get; set; } = new();
    public List<GaleriOge> Galeri { get; set; } = new();
    public List<Sponsor> Sponsorlar { get; set; } = new();

    /// <summary>Puan tablosunda kendi satırımızı vurgulamak için.</summary>
    public const string KulupAdi = "Balikesirspor";
}
