using Microsoft.AspNetCore.Mvc;
using PideYa.Data;

namespace PideYa.Controllers;

public class MenuController : Controller
{
    public IActionResult Index()
    {
        var activos = ProductosEnMemoria.Lista.Where(p => p.Activo).ToList();
        return View(activos);
    }
}
