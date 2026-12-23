using Microsoft.AspNetCore.Mvc;
using PideYa.Services;

namespace PideYa.Controllers;

public sealed class MenuAdminController(CatalogoProductos catalogo) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(catalogo.Todos());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        if (!catalogo.CambiarEstado(id))
            return NotFound();

        return RedirectToAction(nameof(Index));
    }
}
