using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface IOyuncuService
{
    /// <summary>Kadro: aktif oyuncular, pozisyon sirasina gore.</summary>
    Task<List<Oyuncu>> AktifKadroyuGetirAsync();
    Task<List<Oyuncu>> TumunuGetirAsync();
    Task<Oyuncu?> GetirAsync(int id);
    Task<List<Pozisyon>> PozisyonlariGetirAsync();
    Task EkleAsync(Oyuncu oyuncu);
    Task GuncelleAsync(Oyuncu oyuncu);
    Task SilAsync(int id);
}
