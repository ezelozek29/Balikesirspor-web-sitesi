using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class PuanDurumuService : IPuanDurumuService
{
    private readonly BalikesirsporDbContext _db;
    public PuanDurumuService(BalikesirsporDbContext db) => _db = db;

    /// <summary>
    /// Siralama kurali (is kurali - servis katmaninda olmali):
    /// once Puan, esitse Averaj, o da esitse Atilan gol.
    /// </summary>
    public async Task<List<PuanDurumu>> TabloyuGetirAsync(string? sezon = null)
    {
        sezon ??= await GuncelSezonAsync();
        if (sezon is null) return new List<PuanDurumu>();

        return await _db.PuanDurumu.AsNoTracking()
            .Include(p => p.Takim)
            .Where(p => p.Sezon == sezon)
            .OrderByDescending(p => p.Puan)
            .ThenByDescending(p => p.Averaj)
            .ThenByDescending(p => p.AtilanGol)
            .ThenBy(p => p.Takim.Ad)      // sezon başında her şey eşitken alfabetik
            .ToListAsync();
    }

    public Task<string?> GuncelSezonAsync() =>
        _db.PuanDurumu.AsNoTracking()
           .OrderByDescending(p => p.Sezon)
           .Select(p => p.Sezon)
           .FirstOrDefaultAsync();

    public Task<PuanDurumu?> GetirAsync(int id) =>
        _db.PuanDurumu.Include(p => p.Takim).FirstOrDefaultAsync(p => p.Id == id);

    public async Task EkleAsync(PuanDurumu satir)
    {
        _db.PuanDurumu.Add(satir);
        await _db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(PuanDurumu satir)
    {
        var m = await _db.PuanDurumu.FirstOrDefaultAsync(p => p.Id == satir.Id);
        if (m is null) return;
        m.TakimId = satir.TakimId;
        m.Sezon = satir.Sezon;
        m.Grup = satir.Grup;
        m.OynananMac = satir.OynananMac;
        m.Galibiyet = satir.Galibiyet;
        m.Beraberlik = satir.Beraberlik;
        m.Maglubiyet = satir.Maglubiyet;
        m.AtilanGol = satir.AtilanGol;
        m.YenilenGol = satir.YenilenGol;
        // Averaj ve Puan'a DOKUNMUYORUZ - onlari SQL Server hesapliyor.
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        var m = await _db.PuanDurumu.FirstOrDefaultAsync(p => p.Id == id);
        if (m is null) return;
        _db.PuanDurumu.Remove(m);
        await _db.SaveChangesAsync();
    }
}
