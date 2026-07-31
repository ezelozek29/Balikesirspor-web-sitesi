using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class OyuncuController : Controller
{
    private readonly IOyuncuService _oyuncu;
    public OyuncuController(IOyuncuService oyuncu) => _oyuncu = oyuncu;

    public async Task<IActionResult> Index() => View(await _oyuncu.TumunuGetirAsync());

    public async Task<IActionResult> Ekle()
    {
        await PozisyonlariDoldur();
        return View(new Oyuncu { Aktif = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(Oyuncu model)
    {
        if (!ModelState.IsValid) { await PozisyonlariDoldur(model.PozisyonId); return View(model); }
        await _oyuncu.EkleAsync(model);
        TempData["Basari"] = "Oyuncu eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var o = await _oyuncu.GetirAsync(id);
        if (o is null) return NotFound();
        await PozisyonlariDoldur(o.PozisyonId);
        return View(o);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(Oyuncu model)
    {
        if (!ModelState.IsValid) { await PozisyonlariDoldur(model.PozisyonId); return View(model); }
        await _oyuncu.GuncelleAsync(model);
        TempData["Basari"] = "Oyuncu guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await _oyuncu.SilAsync(id);
        TempData["Basari"] = "Oyuncu silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PozisyonlariDoldur(int? seciliId = null)
    {
        var liste = await _oyuncu.PozisyonlariGetirAsync();
        ViewBag.Pozisyonlar = new SelectList(liste, "Id", "Ad", seciliId);
    }
}
