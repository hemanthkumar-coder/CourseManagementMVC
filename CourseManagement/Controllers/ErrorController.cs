using Microsoft.AspNetCore.Mvc;

public class ErrorController : Controller
{
    [Route("Error/404")]
    public IActionResult NotFound404()
    {
        return View("NotFound");
    }

    [Route("Error/500")]
    public IActionResult Error500()
    {
        return View("Error");
    }
}
