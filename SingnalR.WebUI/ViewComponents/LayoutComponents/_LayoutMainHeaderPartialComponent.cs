using Microsoft.AspNetCore.Mvc;

namespace SingnalR.WebUI.ViewComponents.LayoutComponents
{
	public class _LayoutMainHeaderPartialComponent : ViewComponent
	{
		public IViewComponentResult Invoke()
		{
			return View();
		}
	}
}
