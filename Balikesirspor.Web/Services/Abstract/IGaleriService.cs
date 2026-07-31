using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface IGaleriService
{
    Task<List<GaleriOge>> TumunuGetirAsync();
    Task<List<GaleriOge>> IlkNGetirAsync(int adet = 8);
    Task<GaleriOge?> GetirAsync(int id);
    Task EkleAsync(GaleriOge oge);
    Task GuncelleAsync(GaleriOge oge);
    Task SilAsync(int id);
}
