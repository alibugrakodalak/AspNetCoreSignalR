using Microsoft.AspNetCore.Mvc;

namespace SingnalR.WebUI.ViewComponents.LayoutComponents
{
    public class _LayoutHeaderPartialComponent: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
