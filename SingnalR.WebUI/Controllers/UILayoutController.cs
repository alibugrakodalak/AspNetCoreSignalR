using Microsoft.AspNetCore.Mvc;

namespace SingnalR.WebUI.Controllers
{
    public class UILayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
