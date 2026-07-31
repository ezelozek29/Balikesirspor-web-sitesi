using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class DashboardController : Controller
{
    private readonly IHaberService _haber;
    private readonly IOyuncuService _oyuncu;
    private readonly IMacService _mac;
    private readonly IIletisimService _iletisim;
    private readonly IGaleriService _galeri;
    private readonly ISponsorService _sponsor;

    public DashboardController(IHaberService haber, IOyuncuService oyuncu, IMacService mac,
                               IIletisimService iletisim, IGaleriService galeri, ISponsorService sponsor)
    {
        _haber = haber; _oyuncu = oyuncu; _mac = mac;
        _iletisim = iletisim; _galeri = galeri; _sponsor = sponsor;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.HaberSayisi    = (await _haber.TumunuGetirAsync()).Count;
        ViewBag.OyuncuSayisi   = (await _oyuncu.TumunuGetirAsync()).Count;
        ViewBag.MacSayisi      = (await _mac.TumunuGetirAsync()).Count;
        ViewBag.GaleriSayisi   = (await _galeri.TumunuGetirAsync()).Count;
        ViewBag.SponsorSayisi  = (await _sponsor.TumunuGetirAsync()).Count;
        ViewBag.OkunmamisMesaj = await _iletisim.OkunmamisSayisiAsync();
        return View();
    }
}
