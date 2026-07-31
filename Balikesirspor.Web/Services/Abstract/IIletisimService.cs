using Balikesirspor.Web.Entities;

namespace Balikesirspor.Web.Services.Abstract;

public interface IIletisimService
{
    Task MesajKaydetAsync(IletisimMesaji mesaj);
    Task<List<IletisimMesaji>> TumMesajlariGetirAsync();
    Task<int> OkunmamisSayisiAsync();
    Task OkunduIsaretleAsync(int id);
    Task SilAsync(int id);
}
