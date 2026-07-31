using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class MacController : Controller
{
    private readonly IMacService _mac;
    public MacController(IMacService mac) => _mac = mac;

    public async Task<IActionResult> Index() => View(await _mac.TumunuGetirAsync());

    public async Task<IActionResult> Ekle()
    {
        await TakimlariDoldur();
        return View(new Mac { Tarih = DateTime.Today.AddDays(7) });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(Mac model)
    {
        if (!ModelState.IsValid) { await TakimlariDoldur(model); return View(model); }
        try { await _mac.EkleAsync(model); }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await TakimlariDoldur(model);
            return View(model);
        }
        TempData["Basari"] = "Mac eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var m = await _mac.GetirAsync(id);
        if (m is null) return NotFound();
        await TakimlariDoldur(m);
        return View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(Mac model)
    {
        if (!ModelState.IsValid) { await TakimlariDoldur(model); return View(model); }
        try { await _mac.GuncelleAsync(model); }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await TakimlariDoldur(model);
            return View(model);
        }
        TempData["Basari"] = "Mac guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await _mac.SilAsync(id);
        TempData["Basari"] = "Mac silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task TakimlariDoldur(Mac? model = null)
    {
        var liste = await _mac.TakimlariGetirAsync();
        ViewBag.EvSahibiListe  = new SelectList(liste, "Id", "Ad", model?.EvSahibiId);
        ViewBag.DeplasmanListe = new SelectList(liste, "Id", "Ad", model?.DeplasmanId);
    }
}
