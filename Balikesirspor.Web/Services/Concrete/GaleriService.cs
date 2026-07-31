using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class GaleriService : IGaleriService
{
    private readonly BalikesirsporDbContext _db;
    public GaleriService(BalikesirsporDbContext db) => _db = db;

    public Task<List<GaleriOge>> TumunuGetirAsync() =>
        _db.GaleriOgeleri.AsNoTracking()
           .OrderBy(g => g.SiraNo).ThenByDescending(g => g.EklenmeTarihi)
           .ToListAsync();

    public Task<List<GaleriOge>> IlkNGetirAsync(int adet = 8) =>
        _db.GaleriOgeleri.AsNoTracking()
           .OrderBy(g => g.SiraNo).ThenByDescending(g => g.EklenmeTarihi)
           .Take(adet).ToListAsync();

    public Task<GaleriOge?> GetirAsync(int id) =>
        _db.GaleriOgeleri.FirstOrDefaultAsync(g => g.Id == id);

    public async Task EkleAsync(GaleriOge oge)
    {
        oge.EklenmeTarihi = DateTime.Now;
        _db.GaleriOgeleri.Add(oge);
        await _db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(GaleriOge oge)
    {
        var m = await _db.GaleriOgeleri.FirstOrDefaultAsync(g => g.Id == oge.Id);
        if (m is null) return;
        m.Baslik = oge.Baslik; m.DosyaUrl = oge.DosyaUrl;
        m.KapakUrl = oge.KapakUrl; m.Tur = oge.Tur; m.SiraNo = oge.SiraNo;
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        var m = await _db.GaleriOgeleri.FirstOrDefaultAsync(g => g.Id == id);
        if (m is null) return;
        _db.GaleriOgeleri.Remove(m);
        await _db.SaveChangesAsync();
    }
}
