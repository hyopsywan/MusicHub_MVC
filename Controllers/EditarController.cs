using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class EditarController : Controller
{
    public IActionResult Index()
    {
        return RedirectToAction(nameof(EditarPerfil));
    }

    public IActionResult EditarPerfil()
    {
        return View();
    }
}


