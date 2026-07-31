using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface ISponsorService
{
    Task<List<Sponsor>> AktifleriGetirAsync();
    Task<List<Sponsor>> TumunuGetirAsync();
    Task<Sponsor?> GetirAsync(int id);
    Task EkleAsync(Sponsor sponsor);
    Task GuncelleAsync(Sponsor sponsor);
    Task SilAsync(int id);
}
