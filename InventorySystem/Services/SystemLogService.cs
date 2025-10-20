using InventorySystem.Models;
using InventorySystem.Repositories;

namespace InventorySystem.Services
{
	public class SystemLogService : ISystemLogService
	{
		private readonly IRepository<SystemLog> _logRepository;

		public SystemLogService(IRepository<SystemLog> logRepository)
		{
			_logRepository = logRepository;
		}

		public async Task LogAsync(string action, string details, string user = "System")
		{
			var log = new SystemLog
			{
				Action = action,
				User = user,
				Details = details,
				Date = DateTime.Now
			};

			await _logRepository.AddAsync(log);
			await _logRepository.SaveAsync();
		}

		public async Task<IEnumerable<SystemLog>> GetLogsAsync(DateTime? fromDate = null, DateTime? toDate = null)
		{
			var logs = await _logRepository.GetAllAsync();

			if (fromDate.HasValue)
				logs = logs.Where(l => l.Date >= fromDate.Value);

			if (toDate.HasValue)
				logs = logs.Where(l => l.Date <= toDate.Value);

			return logs.OrderByDescending(l => l.Date);
		}
	}
}
