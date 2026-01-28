using Microsoft.AspNetCore.Mvc;

namespace SingnalR.WebUI.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
