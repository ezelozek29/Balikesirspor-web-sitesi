using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class OyuncuService : IOyuncuService
{
    private readonly BalikesirsporDbContext _db;
    public OyuncuService(BalikesirsporDbContext db) => _db = db;

    public Task<List<Oyuncu>> AktifKadroyuGetirAsync() =>
        _db.Oyuncular.AsNoTracking()
           .Include(o => o.Pozisyon)
           .Where(o => o.Aktif)
           .OrderBy(o => o.Pozisyon.SiraNo)
           .ThenBy(o => o.FormaNo)
           .ToListAsync();

    public Task<List<Oyuncu>> TumunuGetirAsync() =>
        _db.Oyuncular.AsNoTracking()
           .Include(o => o.Pozisyon)
           .OrderBy(o => o.Pozisyon.SiraNo).ThenBy(o => o.FormaNo)
           .ToListAsync();

    public Task<Oyuncu?> GetirAsync(int id) =>
        _db.Oyuncular.Include(o => o.Pozisyon).FirstOrDefaultAsync(o => o.Id == id);

    public Task<List<Pozisyon>> PozisyonlariGetirAsync() =>
        _db.Pozisyonlar.AsNoTracking().OrderBy(p => p.SiraNo).ToListAsync();

    public async Task EkleAsync(Oyuncu oyuncu)
    {
        _db.Oyuncular.Add(oyuncu);
        await _db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(Oyuncu oyuncu)
    {
        var m = await _db.Oyuncular.FirstOrDefaultAsync(o => o.Id == oyuncu.Id);
        if (m is null) return;

        m.Ad = oyuncu.Ad;
        m.Soyad = oyuncu.Soyad;
        m.FormaNo = oyuncu.FormaNo;
        m.DogumTarihi = oyuncu.DogumTarihi;
        m.Uyruk = oyuncu.Uyruk;
        m.FotoUrl = oyuncu.FotoUrl;
        m.PozisyonId = oyuncu.PozisyonId;
        m.Aktif = oyuncu.Aktif;
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        var m = await _db.Oyuncular.FirstOrDefaultAsync(o => o.Id == id);
        if (m is null) return;
        _db.Oyuncular.Remove(m);
        await _db.SaveChangesAsync();
    }
}
