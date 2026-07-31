using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class TeknikEkipService : ITeknikEkipService
{
    private readonly BalikesirsporDbContext _db;
    public TeknikEkipService(BalikesirsporDbContext db) => _db = db;

    public Task<List<TeknikEkipUyesi>> AktifleriGetirAsync() =>
        _db.TeknikEkip.AsNoTracking().Where(t => t.Aktif)
           .OrderBy(t => t.SiraNo).ToListAsync();

    public Task<List<TeknikEkipUyesi>> TumunuGetirAsync() =>
        _db.TeknikEkip.AsNoTracking().OrderBy(t => t.SiraNo).ToListAsync();

    public Task<TeknikEkipUyesi?> GetirAsync(int id) =>
        _db.TeknikEkip.FirstOrDefaultAsync(t => t.Id == id);

    public async Task EkleAsync(TeknikEkipUyesi uye)
    {
        _db.TeknikEkip.Add(uye);
        await _db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(TeknikEkipUyesi uye)
    {
        var m = await _db.TeknikEkip.FirstOrDefaultAsync(t => t.Id == uye.Id);
        if (m is null) return;
        m.Ad = uye.Ad; m.Soyad = uye.Soyad; m.Gorev = uye.Gorev;
        m.FotoUrl = uye.FotoUrl; m.SiraNo = uye.SiraNo; m.Aktif = uye.Aktif;
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        var m = await _db.TeknikEkip.FirstOrDefaultAsync(t => t.Id == id);
        if (m is null) return;
        _db.TeknikEkip.Remove(m);
        await _db.SaveChangesAsync();
    }
}
