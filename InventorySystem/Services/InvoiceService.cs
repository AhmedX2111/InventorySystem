using InventorySystem.Models;
using InventorySystem.Repositories;

namespace InventorySystem.Services
{
	public class InvoiceService : IInvoiceService
	{
		private readonly IInvoiceRepository _invoiceRepository;
		private readonly IProductRepository _productRepository;
		private readonly ISystemLogService _logService;

		public InvoiceService(IInvoiceRepository invoiceRepository,
						   IProductRepository productRepository,
						   ISystemLogService logService)
		{
			_invoiceRepository = invoiceRepository;
			_productRepository = productRepository;
			_logService = logService;
		}

		public async Task<Invoice> CreateInvoiceAsync(List<SaleItem> items, string cashierName)
		{
			// Use the repository's transaction method directly
			using var transaction = await _invoiceRepository.BeginTransactionAsync();

			try
			{
				var invoice = new Invoice
				{
					InvoiceNumber = await _invoiceRepository.GenerateInvoiceNumberAsync(),
					Date = DateTime.Now,
					CashierName = cashierName,
					InvoiceItems = new List<InvoiceItem>()
				};

				decimal totalAmount = 0;

				foreach (var item in items)
				{
					var product = await _productRepository.GetByBarcodeAsync(item.Barcode);
					if (product == null)
						throw new Exception($"Product with barcode {item.Barcode} not found");

					if (product.QuantityInStock < item.Quantity)
						throw new Exception($"Insufficient stock for {product.Name}. Available: {product.QuantityInStock}");

					var subtotal = product.Price * item.Quantity;
					totalAmount += subtotal;

					invoice.InvoiceItems.Add(new InvoiceItem
					{
						ProductId = product.Id,
						Quantity = item.Quantity,
						UnitPrice = product.Price,
						Subtotal = subtotal
					});

					// Update stock
					product.QuantityInStock -= item.Quantity;
					await _productRepository.UpdateAsync(product);
				}

				invoice.TotalAmount = totalAmount;

				await _invoiceRepository.AddAsync(invoice);
				await _invoiceRepository.SaveAsync();
				await transaction.CommitAsync();

				await _logService.LogAsync("InvoiceCreated",
					$"Invoice {invoice.InvoiceNumber} created by {cashierName}");

				return invoice;
			}
			catch
			{
				await transaction.RollbackAsync();
				throw;
			}
		}

		public async Task<Invoice> GetInvoiceAsync(int id)
			=> await _invoiceRepository.GetWithItemsAsync(id);

		public async Task<IEnumerable<Invoice>> GetTodayInvoicesAsync()
			=> await _invoiceRepository.GetTodayInvoicesAsync();

		public async Task<(int invoiceCount, int totalQuantity, decimal totalAmount)> GetTodaySalesSummaryAsync()
		{
			var invoices = await _invoiceRepository.GetTodayInvoicesAsync();
			var invoiceCount = invoices.Count();
			var totalAmount = invoices.Sum(i => i.TotalAmount);
			var totalQuantity = invoices.SelectMany(i => i.InvoiceItems).Sum(ii => ii.Quantity);

			return (invoiceCount, totalQuantity, totalAmount);
		}

		public async Task<bool> ResetTodayDataAsync()
		{
			try
			{
				var today = DateTime.Today;
				var todayInvoices = await _invoiceRepository.FindAsync(i => i.Date.Date == today);

				foreach (var invoice in todayInvoices)
				{
					await _invoiceRepository.DeleteAsync(invoice);
				}

				await _invoiceRepository.SaveAsync();
				await _logService.LogAsync("DataReset", "Today's data reset");
				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}
