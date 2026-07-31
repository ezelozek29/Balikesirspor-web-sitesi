using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface IMacService
{
    Task<List<Mac>> GelecekMaclariGetirAsync(int adet = 3);
    Task<List<Mac>> SonSonuclariGetirAsync(int adet = 3);
    Task<List<Mac>> TumunuGetirAsync();
    Task<Mac?> GetirAsync(int id);
    Task<List<Takim>> TakimlariGetirAsync();
    Task EkleAsync(Mac mac);
    Task GuncelleAsync(Mac mac);
    Task SilAsync(int id);
}
