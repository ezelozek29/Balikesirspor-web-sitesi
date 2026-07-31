using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class GaleriController : Controller
{
    private readonly IGaleriService _servis;
    public GaleriController(IGaleriService servis) => _servis = servis;

    public async Task<IActionResult> Index() => View(await _servis.TumunuGetirAsync());

    public IActionResult Ekle() => View(new GaleriOge());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(GaleriOge model)
    {
        if (!ModelState.IsValid) return View(model);
        await _servis.EkleAsync(model);
        TempData["Basari"] = "Galeri öğesi eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Duzenle(int id)
    {
        var m = await _servis.GetirAsync(id);
        return m is null ? NotFound() : View(m);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(GaleriOge model)
    {
        if (!ModelState.IsValid) return View(model);
        await _servis.GuncelleAsync(model);
        TempData["Basari"] = "Galeri öğesi güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await _servis.SilAsync(id);
        TempData["Basari"] = "Galeri öğesi silindi.";
        return RedirectToAction(nameof(Index));
    }
}
