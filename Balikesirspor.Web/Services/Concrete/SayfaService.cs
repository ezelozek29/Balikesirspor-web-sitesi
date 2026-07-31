using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class SayfaService : ISayfaService
{
    private readonly BalikesirsporDbContext _db;

    // DbContext buraya Dependency Injection ile gelir.
    public SayfaService(BalikesirsporDbContext db) => _db = db;

    public Task<List<Sayfa>> TumunuGetirAsync() =>
        _db.Sayfalar.AsNoTracking().OrderBy(s => s.Baslik).ToListAsync();

    public Task<Sayfa?> GetirAsync(int id) =>
        _db.Sayfalar.FirstOrDefaultAsync(s => s.Id == id);

    // AsNoTracking: sadece okuyacaksak EF'in degisiklik takibi yapmasina gerek yok -> daha hizli
    public Task<Sayfa?> SlugIleGetirAsync(string slug) =>
        _db.Sayfalar.AsNoTracking().FirstOrDefaultAsync(s => s.Slug == slug);

    public async Task GuncelleAsync(Sayfa sayfa)
    {
        var mevcut = await _db.Sayfalar.FirstOrDefaultAsync(s => s.Id == sayfa.Id);
        if (mevcut is null) return;

        mevcut.Baslik = sayfa.Baslik;
        mevcut.Icerik = sayfa.Icerik;
        mevcut.GuncellemeTarihi = DateTime.Now;   // is kurali: servis katmaninda
        await _db.SaveChangesAsync();
    }
}
