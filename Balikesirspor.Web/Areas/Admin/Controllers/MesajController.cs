using Balikesirspor.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace Balikesirspor.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class MesajController : Controller
{
    private readonly IIletisimService _iletisim;
    public MesajController(IIletisimService iletisim) => _iletisim = iletisim;

    public async Task<IActionResult> Index() => View(await _iletisim.TumMesajlariGetirAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Okundu(int id)
    {
        await _iletisim.OkunduIsaretleAsync(id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil(int id)
    {
        await _iletisim.SilAsync(id);
        TempData["Basari"] = "Mesaj silindi.";
        return RedirectToAction(nameof(Index));
    }
}
