using InventorySystem.Models;
using InventorySystem.Repositories;

namespace InventorySystem.Services
{
	public class AuthService : IAuthService
	{
		private readonly IRepository<User> _userRepository;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public AuthService(IRepository<User> userRepository, IHttpContextAccessor httpContextAccessor)
		{
			_userRepository = userRepository;
			_httpContextAccessor = httpContextAccessor;
		}

		public async Task<User> AuthenticateAsync(string username, string password)
		{
			var user = await _userRepository.FindAsync(u => u.Username == username && u.Password == password);
			return user.FirstOrDefault();
		}

		public void Login(User user)
		{
			var session = _httpContextAccessor.HttpContext.Session;
			session.SetString("UserId", user.Id.ToString());
			session.SetString("Username", user.Username);
			session.SetString("Role", user.Role);
		}

		public void Logout()
		{
			var session = _httpContextAccessor.HttpContext.Session;
			session.Clear();
		}

		public User GetCurrentUser()
		{
			var session = _httpContextAccessor.HttpContext.Session;
			var userId = session.GetString("UserId");

			if (string.IsNullOrEmpty(userId)) return null;

			return new User
			{
				Id = int.Parse(userId),
				Username = session.GetString("Username"),
				Role = session.GetString("Role")
			};
		}

		public bool IsLoggedIn() => GetCurrentUser() != null;
		public bool IsAdmin() => GetCurrentUser()?.Role == "Admin";
		public bool IsCashier() => GetCurrentUser()?.Role == "Cashier";
	}
}
