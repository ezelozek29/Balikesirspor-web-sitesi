using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class MacService : IMacService
{
    private readonly BalikesirsporDbContext _db;
    public MacService(BalikesirsporDbContext db) => _db = db;

    // Ayni tabloya iki FK oldugu icin IKI AYRI Include gerekir.
    private IQueryable<Mac> Sorgu() =>
        _db.Maclar.AsNoTracking()
           .Include(m => m.EvSahibi)
           .Include(m => m.Deplasman);

    // DateTime.Now değil DateTime.Today: saati girilmemiş (00:00) maçlar
    // maç gününde listeden düşmesin diye.
    public Task<List<Mac>> GelecekMaclariGetirAsync(int adet = 3) =>
        Sorgu().Where(m => !m.Oynandi && m.Tarih >= DateTime.Today)
               .OrderBy(m => m.Tarih)
               .Take(adet)
               .ToListAsync();

    public Task<List<Mac>> SonSonuclariGetirAsync(int adet = 3) =>
        Sorgu().Where(m => m.Oynandi)
               .OrderByDescending(m => m.Tarih)
               .Take(adet)
               .ToListAsync();

    public Task<List<Mac>> TumunuGetirAsync() =>
        Sorgu().OrderByDescending(m => m.Tarih).ToListAsync();

    public Task<Mac?> GetirAsync(int id) =>
        _db.Maclar.Include(m => m.EvSahibi).Include(m => m.Deplasman)
                  .FirstOrDefaultAsync(m => m.Id == id);

    public Task<List<Takim>> TakimlariGetirAsync() =>
        _db.Takimlar.AsNoTracking().OrderBy(t => t.Ad).ToListAsync();

    public async Task EkleAsync(Mac mac)
    {
        // Is kurali: ev sahibi ile deplasman ayni takim olamaz
        if (mac.EvSahibiId == mac.DeplasmanId)
            throw new InvalidOperationException("Ev sahibi ve deplasman takimi ayni olamaz.");

        _db.Maclar.Add(mac);
        await _db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(Mac mac)
    {
        if (mac.EvSahibiId == mac.DeplasmanId)
            throw new InvalidOperationException("Ev sahibi ve deplasman takimi ayni olamaz.");

        var m = await _db.Maclar.FirstOrDefaultAsync(x => x.Id == mac.Id);
        if (m is null) return;

        m.EvSahibiId = mac.EvSahibiId;
        m.DeplasmanId = mac.DeplasmanId;
        m.Tarih = mac.Tarih;
        m.Stadyum = mac.Stadyum;
        m.Hafta = mac.Hafta;
        m.EvSkor = mac.EvSkor;
        m.DeplasmanSkor = mac.DeplasmanSkor;
        m.Oynandi = mac.Oynandi;
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        var m = await _db.Maclar.FirstOrDefaultAsync(x => x.Id == id);
        if (m is null) return;
        _db.Maclar.Remove(m);
        await _db.SaveChangesAsync();
    }
}
