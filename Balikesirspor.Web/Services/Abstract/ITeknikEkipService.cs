using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface ITeknikEkipService
{
    Task<List<TeknikEkipUyesi>> AktifleriGetirAsync();
    Task<List<TeknikEkipUyesi>> TumunuGetirAsync();
    Task<TeknikEkipUyesi?> GetirAsync(int id);
    Task EkleAsync(TeknikEkipUyesi uye);
    Task GuncelleAsync(TeknikEkipUyesi uye);
    Task SilAsync(int id);
}
