using InventorySystem.Models;

namespace InventorySystem.Repositories
{
	public interface IInvoiceRepository : IRepository<Invoice>
	{
		Task<Invoice> GetWithItemsAsync(int id);
		Task<IEnumerable<Invoice>> GetTodayInvoicesAsync();
		Task<decimal> GetTodayTotalSalesAsync();
		Task<int> GetTodayInvoiceCountAsync();
		Task<string> GenerateInvoiceNumberAsync();
	}
}
