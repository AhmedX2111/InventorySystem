using InventorySystem.Models;

namespace InventorySystem.Services
{
	public class SaleItem
	{
		public string Barcode { get; set; }
		public int Quantity { get; set; }
	}
	public interface IInvoiceService
	{
		Task<Invoice> CreateInvoiceAsync(List<SaleItem> items, string cashierName);
		Task<Invoice> GetInvoiceAsync(int id);
		Task<IEnumerable<Invoice>> GetTodayInvoicesAsync();
		Task<(int invoiceCount, int totalQuantity, decimal totalAmount)> GetTodaySalesSummaryAsync();
		Task<bool> ResetTodayDataAsync();
	}
}
