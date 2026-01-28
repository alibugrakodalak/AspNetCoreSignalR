using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SignalR.EntityLayer.Entities;
using SingnalR.WebUI.Dtos.IdentityDtos;

namespace SingnalR.WebUI.Controllers
{
	public class SettingController : Controller
	{
		private readonly UserManager<AppUser> _userManager;

		public SettingController(UserManager<AppUser> userManager)
		{
			_userManager = userManager;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var values = await _userManager.FindByNameAsync(User.Identity.Name);
			UserEditDto userEditDto = new UserEditDto();
			userEditDto.Name		= values.Name;
			userEditDto.Surname		= values.Surname;
			userEditDto.Email		= values.Email;
			userEditDto.Username	= values.UserName;
			return View(userEditDto);
		}

		[HttpPost]
		public async Task<IActionResult> Index(UserEditDto userEditDto)
		{
			if(userEditDto.Password == userEditDto.ConfirmPassword)
			{
				var user		  = await _userManager.FindByNameAsync(User.Identity.Name);
				user.Name		  = userEditDto.Name;
				user.Surname	  = userEditDto.Surname;
				user.Email		  = userEditDto.Email;
				user.UserName	  = userEditDto.Username;
				user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, userEditDto.Password);
				await _userManager.UpdateAsync(user);
				return RedirectToAction("Index", "Category");
			}
			return View();
		}
	}
}
