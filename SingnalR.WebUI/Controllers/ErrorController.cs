using Microsoft.AspNetCore.Mvc;

namespace SingnalR.WebUI.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult NotFount404Page()
        {
            return View();
        }
    }
}
