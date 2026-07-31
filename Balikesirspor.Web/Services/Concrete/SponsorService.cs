using Balikesirspor.Web.Data;
using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace Balikesirspor.Web.Services.Concrete;

public class SponsorService : ISponsorService
{
    private readonly BalikesirsporDbContext _db;
    public SponsorService(BalikesirsporDbContext db) => _db = db;

    public Task<List<Sponsor>> AktifleriGetirAsync() =>
        _db.Sponsorlar.AsNoTracking().Where(s => s.Aktif)
           .OrderBy(s => s.Seviye).ThenBy(s => s.SiraNo).ToListAsync();

    public Task<List<Sponsor>> TumunuGetirAsync() =>
        _db.Sponsorlar.AsNoTracking()
           .OrderBy(s => s.Seviye).ThenBy(s => s.SiraNo).ToListAsync();

    public Task<Sponsor?> GetirAsync(int id) =>
        _db.Sponsorlar.FirstOrDefaultAsync(s => s.Id == id);

    public async Task EkleAsync(Sponsor sponsor)
    {
        _db.Sponsorlar.Add(sponsor);
        await _db.SaveChangesAsync();
    }

    public async Task GuncelleAsync(Sponsor sponsor)
    {
        var m = await _db.Sponsorlar.FirstOrDefaultAsync(s => s.Id == sponsor.Id);
        if (m is null) return;
        m.Ad = sponsor.Ad; m.LogoUrl = sponsor.LogoUrl; m.WebUrl = sponsor.WebUrl;
        m.Seviye = sponsor.Seviye; m.SiraNo = sponsor.SiraNo; m.Aktif = sponsor.Aktif;
        await _db.SaveChangesAsync();
    }

    public async Task SilAsync(int id)
    {
        var m = await _db.Sponsorlar.FirstOrDefaultAsync(s => s.Id == id);
        if (m is null) return;
        _db.Sponsorlar.Remove(m);
        await _db.SaveChangesAsync();
    }
}
