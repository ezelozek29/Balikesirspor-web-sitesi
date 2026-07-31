using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class TeknikEkipController : Controller
{
    private readonly ITeknikEkipService _servis;
    public TeknikEkipController(ITeknikEkipService servis) => _servis = servis;

    public async Task<IActionResult> Index() => View(await _servis.TumunuGetirAsync());

    public IActionResult Ekle() => View(new TeknikEkipUyesi { Aktif = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(TeknikEkipUyesi model)
    {
        if (!ModelState.IsValid) return View(model);
        await _servis.EkleAsync(model);
        TempData["Basari"] = "Ekip üyesi eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var m = await _servis.GetirAsync(id);
        return m is null ? NotFound() : View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(TeknikEkipUyesi model)
    {
        if (!ModelState.IsValid) return View(model);
        await _servis.GuncelleAsync(model);
        TempData["Basari"] = "Ekip üyesi güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await _servis.SilAsync(id);
        TempData["Basari"] = "Ekip üyesi silindi.";
        return RedirectToAction(nameof(Index));
    }
}
