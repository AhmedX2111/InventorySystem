using InventorySystem.Data;
using InventorySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace InventorySystem.Repositories
{
	public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
	{
		public InvoiceRepository(ApplicationDbContext context) : base(context) { }

		public async Task<Invoice> GetWithItemsAsync(int id)
			=> await _dbSet
				.Include(i => i.InvoiceItems)
				.ThenInclude(ii => ii.Product)
				.FirstOrDefaultAsync(i => i.Id == id);

		public async Task<IEnumerable<Invoice>> GetTodayInvoicesAsync()
		{
			var today = DateTime.Today;
			return await _dbSet
				.Include(i => i.InvoiceItems)
				.ThenInclude(ii => ii.Product)
				.Where(i => i.Date.Date == today)
				.OrderByDescending(i => i.Date)
				.ToListAsync();
		}

		public async Task<decimal> GetTodayTotalSalesAsync()
		{
			var today = DateTime.Today;
			return await _dbSet
				.Where(i => i.Date.Date == today)
				.SumAsync(i => i.TotalAmount);
		}

		public async Task<int> GetTodayInvoiceCountAsync()
		{
			var today = DateTime.Today;
			return await _dbSet
				.CountAsync(i => i.Date.Date == today);
		}

		public async Task<string> GenerateInvoiceNumberAsync()
		{
			var today = DateTime.Today;
			var count = await _dbSet
				.CountAsync(i => i.Date.Date == today);

			return $"INV-{today:yyyyMMdd}-{count + 1:000}";
		}
	}
}
