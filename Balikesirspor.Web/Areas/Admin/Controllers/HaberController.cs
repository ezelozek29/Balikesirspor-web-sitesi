using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class HaberController : Controller
{
    private readonly IHaberService _haber;
    public HaberController(IHaberService haber) => _haber = haber;

    public async Task<IActionResult> Index() => View(await _haber.TumunuGetirAsync());

    public async Task<IActionResult> Ekle()
    {
        await KategorileriDoldur();
        return View(new Haber { Aktif = true, YayinTarihi = DateTime.Now });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(Haber model)
    {
        if (!ModelState.IsValid) { await KategorileriDoldur(model.KategoriId); return View(model); }
        await _haber.EkleAsync(model);
        TempData["Basari"] = "Haber eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var h = await _haber.GetirAsync(id);
        if (h is null) return NotFound();
        await KategorileriDoldur(h.KategoriId);
        return View(h);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(Haber model)
    {
        if (!ModelState.IsValid) { await KategorileriDoldur(model.KategoriId); return View(model); }
        await _haber.GuncelleAsync(model);
        TempData["Basari"] = "Haber guncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await _haber.SilAsync(id);
        TempData["Basari"] = "Haber silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task KategorileriDoldur(int? seciliId = null)
    {
        var liste = await _haber.KategorileriGetirAsync();
        ViewBag.Kategoriler = new SelectList(liste, "Id", "Ad", seciliId);
    }
}
