using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction(nameof(HomeLogada));
        }

        return View();
    }

    [Authorize]
    public IActionResult HomeLogada()
    {
        return View();
    }
}