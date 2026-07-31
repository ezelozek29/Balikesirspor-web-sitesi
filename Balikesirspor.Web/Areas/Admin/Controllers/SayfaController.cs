using Balikesirspor.Web.Entities;
using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class SayfaController : Controller
{
    private readonly ISayfaService _sayfa;
    public SayfaController(ISayfaService sayfa) => _sayfa = sayfa;

    public async Task<IActionResult> Index() => View(await _sayfa.TumunuGetirAsync());

    public async Task<IActionResult> Duzenle(int id)
    {
        var s = await _sayfa.GetirAsync(id);
        if (s is null) return NotFound();
        return View(s);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(Sayfa model)
    {
        if (!ModelState.IsValid) return View(model);

        await _sayfa.GuncelleAsync(model);
        TempData["Basari"] = "Sayfa guncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
