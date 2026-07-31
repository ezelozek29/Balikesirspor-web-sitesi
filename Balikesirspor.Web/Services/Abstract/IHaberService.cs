using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface IHaberService
{
    /// <summary>Anasayfa icin: aktif haberler, tarihe gore azalan, ilk N tane.</summary>
    Task<List<Haber>> SonHaberleriGetirAsync(int adet = 6);
    Task<List<Haber>> TumunuGetirAsync();
    Task<Haber?> GetirAsync(int id);
    Task<List<HaberKategori>> KategorileriGetirAsync();
    Task EkleAsync(Haber haber);
    Task GuncelleAsync(Haber haber);
    Task SilAsync(int id);
}
