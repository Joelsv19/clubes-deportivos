using Microsoft.AspNetCore.Mvc;

namespace ClubesDeportivos.Controllers;

public class ErrorController : Controller
{
    [Route("/error/{codigo:int?}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Index(int? codigo)
    {
        return View("~/Views/Shared/Error.cshtml", codigo ?? Response.StatusCode);
    }
}
