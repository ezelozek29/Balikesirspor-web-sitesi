using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class HaberService : IHaberService
{
    private readonly BalikesirsporDbContext _db;
    public HaberService(BalikesirsporDbContext db) => _db = db;

    // Include: iliskili Kategori'yi de getirir. Yazilmazsa haber.Kategori NULL gelir
    // ve View'da NullReferenceException alirsin. (N+1 problemi de boyle onlenir.)
    public Task<List<Haber>> SonHaberleriGetirAsync(int adet = 6) =>
        _db.Haberler
           .AsNoTracking()
           .Include(h => h.Kategori)
           .Where(h => h.Aktif)                       // is kurali
           .OrderByDescending(h => h.YayinTarihi)
           .Take(adet)
           .ToListAsync();

    public Task<List<Haber>> TumunuGetirAsync() =>
        _db.Haberler.AsNoTracking()
           .Include(h => h.Kategori)
           .OrderByDescending(h => h.YayinTarihi)
           .ToListAsync();

    public Task<Haber?> GetirAsync(int id) =>
        _db.Haberler.Include(h => h.Kategori).FirstOrDefaultAsync(h => h.Id == id);

    public Task<List<HaberKategori>> KategorileriGetirAsync() =>
        _db.HaberKategorileri.AsNoTracking().OrderBy(k => k.Ad).ToListAsync();

    public async Task EkleAsync(Haber haber)
    {
        if (haber.YayinTarihi == default) haber.YayinTarihi = DateTime.Now;
        _db.Haberler.Add(haber);
        await _db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(Haber haber)
    {
        var m = await _db.Haberler.FirstOrDefaultAsync(h => h.Id == haber.Id);
        if (m is null) return;

        m.Baslik = haber.Baslik;
        m.Ozet = haber.Ozet;
        m.Icerik = haber.Icerik;
        m.ResimUrl = haber.ResimUrl;
        m.KategoriId = haber.KategoriId;
        m.Aktif = haber.Aktif;
        m.YayinTarihi = haber.YayinTarihi;
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        var m = await _db.Haberler.FirstOrDefaultAsync(h => h.Id == id);
        if (m is null) return;
        _db.Haberler.Remove(m);
        await _db.SaveChangesAsync();
    }
}
