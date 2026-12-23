using Microsoft.AspNetCore.Mvc;
using PideYa.Services;

namespace PideYa.Controllers;

public sealed class MenuController(CatalogoProductos catalogo) : Controller
{
    [HttpGet]
    public IActionResult Index() => View(catalogo.Activos());
}
