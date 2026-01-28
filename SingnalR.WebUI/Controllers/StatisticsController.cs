using Microsoft.AspNetCore.Mvc;

namespace SingnalR.WebUI.Controllers
{
    public class StatisticsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
