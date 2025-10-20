using InventorySystem.Models;
using InventorySystem.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace InventorySystem.Controllers
{
    public class HomeController : Controller
    {
		private readonly IAuthService _authService;

		public HomeController(IAuthService authService)
		{
			_authService = authService;
		}

		public IActionResult Index()
		{
			if (_authService.IsLoggedIn())
			{
				return _authService.IsAdmin()
					? RedirectToAction("Dashboard", "Admin")
					: RedirectToAction("Dashboard", "Cashier");
			}
			return RedirectToAction("Login");
		}

		[HttpGet]
		public IActionResult Login() => View();

		[HttpPost]
		public async Task<IActionResult> Login(string username, string password)
		{
			var user = await _authService.AuthenticateAsync(username, password);
			if (user != null)
			{
				_authService.Login(user);

				return user.Role switch
				{
					"Admin" => RedirectToAction("Dashboard", "Admin"),
					"Cashier" => RedirectToAction("Dashboard", "Cashier"),
					_ => RedirectToAction("Login")
				};
			}

			ViewBag.Error = "Invalid username or password";
			return View();
		}

		[HttpPost]
		public IActionResult Logout()
		{
			_authService.Logout();
			return RedirectToAction("Login");
		}
	}
}
