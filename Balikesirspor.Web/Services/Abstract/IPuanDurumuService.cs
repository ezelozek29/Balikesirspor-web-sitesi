using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface IPuanDurumuService
{
    /// <summary>Puan -> Averaj -> Atilan gol sirasiyla siralanmis tablo.</summary>
    Task<List<PuanDurumu>> TabloyuGetirAsync(string? sezon = null);
    Task<string?> GuncelSezonAsync();
    Task<PuanDurumu?> GetirAsync(int id);
    Task EkleAsync(PuanDurumu satir);
    Task GuncelleAsync(PuanDurumu satir);
    Task SilAsync(int id);
}
