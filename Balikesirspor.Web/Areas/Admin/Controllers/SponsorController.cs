using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class SponsorController : Controller
{
    private readonly ISponsorService _servis;
    public SponsorController(ISponsorService servis) => _servis = servis;

    public async Task<IActionResult> Index() => View(await _servis.TumunuGetirAsync());

    public IActionResult Ekle() => View(new Sponsor { Aktif = true, Seviye = SponsorSeviyesi.Destekci });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(Sponsor model)
    {
        if (!ModelState.IsValid) return View(model);
        await _servis.EkleAsync(model);
        TempData["Basari"] = "Sponsor eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var m = await _servis.GetirAsync(id);
        return m is null ? NotFound() : View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(Sponsor model)
    {
        if (!ModelState.IsValid) return View(model);
        await _servis.GuncelleAsync(model);
        TempData["Basari"] = "Sponsor güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await _servis.SilAsync(id);
        TempData["Basari"] = "Sponsor silindi.";
        return RedirectToAction(nameof(Index));
    }
}
