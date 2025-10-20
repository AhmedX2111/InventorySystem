using InventorySystem.Models;

namespace InventorySystem.Services
{
	public interface ISystemLogService
	{
		Task LogAsync(string action, string details, string user = "System");
		Task<IEnumerable<SystemLog>> GetLogsAsync(DateTime? fromDate = null, DateTime? toDate = null);
	}
}
