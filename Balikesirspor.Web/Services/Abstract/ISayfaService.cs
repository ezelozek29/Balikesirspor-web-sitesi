using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface ISayfaService
{
    Task<List<Sayfa>> TumunuGetirAsync();
    Task<Sayfa?> GetirAsync(int id);
    Task<Sayfa?> SlugIleGetirAsync(string slug);
    Task GuncelleAsync(Sayfa sayfa);
}
