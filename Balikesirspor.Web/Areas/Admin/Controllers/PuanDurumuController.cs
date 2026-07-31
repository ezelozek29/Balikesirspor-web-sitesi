using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class PuanDurumuController : Controller
{
    private readonly IPuanDurumuService _servis;
    private readonly IMacService _macServis;   // takım listesi için

    public PuanDurumuController(IPuanDurumuService servis, IMacService macServis)
    {
        _servis = servis;
        _macServis = macServis;
    }

    public async Task<IActionResult> Index() => View(await _servis.TabloyuGetirAsync());

    public async Task<IActionResult> Ekle()
    {
        await TakimlariDoldur();
        var sezon = await _servis.GuncelSezonAsync();
        return View(new PuanDurumu { Sezon = sezon ?? $"{DateTime.Now.Year}-{DateTime.Now.Year + 1}" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(PuanDurumu model)
    {
        if (!ModelState.IsValid) { await TakimlariDoldur(model.TakimId); return View(model); }
        await _servis.EkleAsync(model);
        TempData["Basari"] = "Satır eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var m = await _servis.GetirAsync(id);
        if (m is null) return NotFound();
        await TakimlariDoldur(m.TakimId);
        return View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(PuanDurumu model)
    {
        if (!ModelState.IsValid) { await TakimlariDoldur(model.TakimId); return View(model); }
        await _servis.GuncelleAsync(model);
        TempData["Basari"] = "Satır güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await _servis.SilAsync(id);
        TempData["Basari"] = "Satır silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task TakimlariDoldur(int? secili = null)
    {
        var liste = await _macServis.TakimlariGetirAsync();
        ViewBag.Takimlar = new SelectList(liste, "Id", "Ad", secili);
    }
}
