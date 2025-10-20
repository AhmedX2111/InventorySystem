using InventorySystem.Models;

namespace InventorySystem.Services
{
	public interface IAuthService
	{
		Task<User> AuthenticateAsync(string username, string password);
		void Login(User user);
		void Logout();
		User GetCurrentUser();
		bool IsLoggedIn();
		bool IsAdmin();
		bool IsCashier();
	}
}
