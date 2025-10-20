using InventorySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Controllers
{
	public class CashierController : Controller
	{
		private readonly IAuthService _authService;
		private readonly IProductService _productService;
		private readonly IInvoiceService _invoiceService;
		private readonly ISystemLogService _logService;

		public CashierController(IAuthService authService, IProductService productService, IInvoiceService invoiceService, ISystemLogService logService)
		{
			_authService = authService;
			_productService = productService;
			_invoiceService = invoiceService;
			_logService = logService;
		}

		private void CheckCashierAccess()
		{
			if (!_authService.IsCashier())
			{
				Response.Redirect("/Home/Login");
			}
		}

		public IActionResult Dashboard()
		{
			CheckCashierAccess();
			ViewBag.Username = _authService.GetCurrentUser()?.Username;
			return View();
		}

		// Update the GetProductByBarcode method in CashierController.cs
		[HttpGet]
		public async Task<JsonResult> GetProductByBarcode(string barcode)
		{
			CheckCashierAccess();

			if (string.IsNullOrWhiteSpace(barcode))
			{
				return Json(new { success = false, message = "Barcode cannot be empty" });
			}

			try
			{
				var product = await _productService.GetProductByBarcodeAsync(barcode.Trim());
				if (product == null)
				{
					// Log the failed barcode scan
					await _logService.LogAsync("BarcodeScanFailed", $"Barcode not found: {barcode}");
					return Json(new { success = false, message = "Product not found" });
				}

				// Check stock availability
				if (product.QuantityInStock <= 0)
				{
					return Json(new
					{
						success = false,
						message = $"Product out of stock. Only {product.QuantityInStock} available"
					});
				}

				// Log successful scan
				await _logService.LogAsync("BarcodeScanned", $"Product scanned: {product.Name}",
										  _authService.GetCurrentUser()?.Username);

				return Json(new
				{
					success = true,
					product = new
					{
						id = product.Id,
						barcode = product.Barcode,
						name = product.Name,
						price = product.Price,
						stock = product.QuantityInStock
					}
				});
			}
			catch (Exception ex)
			{
				await _logService.LogAsync("BarcodeScanError", $"Error scanning barcode: {ex.Message}");
				return Json(new { success = false, message = "Error scanning product" });
			}
		}
		

		// Update the CreateInvoice method in CashierController.cs
		[HttpPost]
		public async Task<JsonResult> CreateInvoice([FromBody] List<SaleItem> items)
		{
			CheckCashierAccess();
			try
			{
				if (items == null || !items.Any())
				{
					return Json(new { success = false, message = "No items in cart" });
				}

				var cashierName = _authService.GetCurrentUser()?.Username ?? "Unknown";
				var invoice = await _invoiceService.CreateInvoiceAsync(items, cashierName);

				return Json(new
				{
					success = true,
					invoiceId = invoice.Id,
					invoiceNumber = invoice.InvoiceNumber
				});
			}
			catch (Exception ex)
			{
				// Log the actual error for debugging
				Console.WriteLine($"Error creating invoice: {ex.Message}");
				Console.WriteLine($"Stack trace: {ex.StackTrace}");
				return Json(new { success = false, message = ex.Message });
			}
		}

		[HttpGet]
		public async Task<IActionResult> PrintInvoice(int id)
		{
			CheckCashierAccess();
			var invoice = await _invoiceService.GetInvoiceAsync(id);
			if (invoice == null)
			{
				return NotFound();
			}
			return View(invoice);
		}

		
	}
}
