using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Models;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Balikesirspor.Web.Controllers;

public class HomeController : Controller
{
    // DİKKAT: Controller DbContext'i TANIMAZ. Sadece interface'leri tanır.
    // Bu sınıfın içinde tek bir LINQ/SQL sorgusu yoktur.
    private readonly IHaberService _haberService;
    private readonly IOyuncuService _oyuncuService;
    private readonly IMacService _macService;
    private readonly ISayfaService _sayfaService;
    private readonly IIletisimService _iletisimService;
    private readonly ITeknikEkipService _teknikEkipService;
    private readonly IPuanDurumuService _puanService;
    private readonly IGaleriService _galeriService;
    private readonly ISponsorService _sponsorService;

    public HomeController(
        IHaberService haberService,
        IOyuncuService oyuncuService,
        IMacService macService,
        ISayfaService sayfaService,
        IIletisimService iletisimService,
        ITeknikEkipService teknikEkipService,
        IPuanDurumuService puanService,
        IGaleriService galeriService,
        ISponsorService sponsorService)
    {
        _haberService = haberService;
        _oyuncuService = oyuncuService;
        _macService = macService;
        _sayfaService = sayfaService;
        _iletisimService = iletisimService;
        _teknikEkipService = teknikEkipService;
        _puanService = puanService;
        _galeriService = galeriService;
        _sponsorService = sponsorService;
    }

    public async Task<IActionResult> Index()
    {
        // Controller'ın tek işi: servisleri çağırıp ViewModel'i doldurmak.
        var model = new AnasayfaViewModel
        {
            Kulup          = await _sayfaService.SlugIleGetirAsync("kulup"),
            Hakkimizda     = await _sayfaService.SlugIleGetirAsync("hakkimizda"),
            IletisimBilgi  = await _sayfaService.SlugIleGetirAsync("iletisim"),
            Kadro          = await _oyuncuService.AktifKadroyuGetirAsync(),
            TeknikEkip     = await _teknikEkipService.AktifleriGetirAsync(),
            GelecekMaclar  = await _macService.GelecekMaclariGetirAsync(4),
            SonSonuclar    = await _macService.SonSonuclariGetirAsync(4),
            PuanTablosu    = await _puanService.TabloyuGetirAsync(),
            Sezon          = await _puanService.GuncelSezonAsync(),
            SonHaberler    = await _haberService.SonHaberleriGetirAsync(6),
            Galeri         = await _galeriService.IlkNGetirAsync(6),
            Sponsorlar     = await _sponsorService.AktifleriGetirAsync()
        };
        return View(model);
    }

    public async Task<IActionResult> HaberDetay(int id)
    {
        var haber = await _haberService.GetirAsync(id);
        if (haber is null || !haber.Aktif) return NotFound();
        return View(haber);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]   // CSRF koruması
    public async Task<IActionResult> MesajGonder(IletisimMesaji mesaj)
    {
        if (!ModelState.IsValid)
        {
            TempData["MesajHata"] = "Lütfen formu eksiksiz doldurun.";
            return RedirectToAction("Index", "Home", null, "iletisim");
        }

        await _iletisimService.MesajKaydetAsync(mesaj);
        TempData["MesajBasari"] = "Mesajınız iletildi. Teşekkür ederiz.";

        // POST-Redirect-GET: F5'te formun tekrar gönderilmesini önler
        return RedirectToAction("Index", "Home", null, "iletisim");
    }
}
