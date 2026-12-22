using Microsoft.AspNetCore.Mvc;
using PideYa.Data;

namespace PideYa.Controllers;

public class MenuAdminController : Controller
{
    public IActionResult Index() => View(ProductosEnMemoria.Lista);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        var producto = ProductosEnMemoria.Lista.FirstOrDefault(p => p.Id == id);
        if (producto is not null)
            producto.Activo = !producto.Activo;

        return RedirectToAction(nameof(Index));
    }
}
