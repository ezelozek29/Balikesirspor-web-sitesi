using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class IletisimService : IIletisimService
{
    private readonly BalikesirsporDbContext _db;
    public IletisimService(BalikesirsporDbContext db) => _db = db;

    public async Task MesajKaydetAsync(IletisimMesaji mesaj)
    {
        mesaj.Tarih = DateTime.Now;
        mesaj.Okundu = false;
        _db.IletisimMesajlari.Add(mesaj);
        await _db.SaveChangesAsync();
    }

    public Task<List<IletisimMesaji>> TumMesajlariGetirAsync() =>
        _db.IletisimMesajlari.AsNoTracking().OrderByDescending(m => m.Tarih).ToListAsync();

    public Task<int> OkunmamisSayisiAsync() =>
        _db.IletisimMesajlari.CountAsync(m => !m.Okundu);

    public async Task OkunduIsaretleAsync(int id)
    {
        var m = await _db.IletisimMesajlari.FirstOrDefaultAsync(x => x.Id == id);
        if (m is null) return;
        m.Okundu = true;
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        var m = await _db.IletisimMesajlari.FirstOrDefaultAsync(x => x.Id == id);
        if (m is null) return;
        _db.IletisimMesajlari.Remove(m);
        await _db.SaveChangesAsync();
    }
}
