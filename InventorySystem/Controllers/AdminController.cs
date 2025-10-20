using InventorySystem.Models;
using InventorySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventorySystem.Controllers
{
	public class AdminController : Controller
	{
		private readonly IAuthService _authService;
		private readonly IProductService _productService;
		private readonly IInvoiceService _invoiceService;

		public AdminController(IAuthService authService, IProductService productService, IInvoiceService invoiceService)
		{
			_authService = authService;
			_productService = productService;
			_invoiceService = invoiceService;
		}

		private void CheckAdminAccess()
		{
			if (!_authService.IsAdmin())
			{
				Response.Redirect("/Home/Login");
			}
		}

		public IActionResult Dashboard()
		{
			CheckAdminAccess();
			ViewBag.Username = _authService.GetCurrentUser()?.Username;
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> Products()
		{
			CheckAdminAccess();
			ViewBag.Username = _authService.GetCurrentUser()?.Username;
			var products = await _productService.GetAllProductsAsync();
			var summary = await _productService.GetInventorySummaryAsync();

			ViewBag.TotalProducts = summary.totalProducts;
			ViewBag.TotalStockValue = summary.totalStockValue;

			return View(products);
		}

		[HttpPost]
		public async Task<IActionResult> AddProduct(Product product)
		{
			CheckAdminAccess();
			if (await _productService.AddProductAsync(product))
			{
				TempData["Success"] = "Product added successfully!";
			}
			else
			{
				TempData["Error"] = "Failed to add product. Barcode might already exist.";
			}
			return RedirectToAction("Products");
		}

		[HttpPost]
		public async Task<IActionResult> UpdateProduct(Product product)
		{
			CheckAdminAccess();
			if (await _productService.UpdateProductAsync(product))
			{
				TempData["Success"] = "Product updated successfully!";
			}
			else
			{
				TempData["Error"] = "Failed to update product.";
			}
			return RedirectToAction("Products");
		}

		[HttpPost]
		public async Task<IActionResult> DeleteProduct(int id)
		{
			CheckAdminAccess();
			if (await _productService.DeleteProductAsync(id))
			{
				TempData["Success"] = "Product deleted successfully!";
			}
			else
			{
				TempData["Error"] = "Failed to delete product.";
			}
			return RedirectToAction("Products");
		}

		[HttpGet]
		public async Task<IActionResult> Reports()
		{
			CheckAdminAccess();
			var summary = await _invoiceService.GetTodaySalesSummaryAsync();
			var invoices = await _invoiceService.GetTodayInvoicesAsync();

			ViewBag.InvoiceCount = summary.invoiceCount;
			ViewBag.TotalQuantity = summary.totalQuantity;
			ViewBag.TotalAmount = summary.totalAmount;

			return View(invoices);
		}

		[HttpPost]
		public async Task<IActionResult> ResetTodayData()
		{
			CheckAdminAccess();
			if (await _invoiceService.ResetTodayDataAsync())
			{
				TempData["Success"] = "Today's data reset successfully!";
			}
			else
			{
				TempData["Error"] = "Failed to reset today's data.";
			}
			return RedirectToAction("Reports");
		}

		[HttpGet]
		public async Task<IActionResult> ExportDailyReport()
		{
			CheckAdminAccess();
			var invoices = await _invoiceService.GetTodayInvoicesAsync();
			var summary = await _invoiceService.GetTodaySalesSummaryAsync();

			// Simple CSV export
			var csv = "Invoice Number,Date,Cashier,Total Amount\n";
			foreach (var invoice in invoices)
			{
				csv += $"{invoice.InvoiceNumber},{invoice.Date:yyyy-MM-dd HH:mm},{invoice.CashierName},{invoice.TotalAmount:C}\n";
			}
			csv += $"\nSummary\nTotal Invoices:,{summary.invoiceCount}\nTotal Quantity:,{summary.totalQuantity}\nTotal Sales:,{summary.totalAmount:C}";

			var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
			return File(bytes, "text/csv", $"DailyReport-{DateTime.Today:yyyyMMdd}.csv");
		}

		// Add this method to AdminController.cs
		[HttpGet]
		public async Task<JsonResult> GetDashboardStats()
		{
			CheckAdminAccess();

			try
			{
				var productSummary = await _productService.GetInventorySummaryAsync();
				var salesSummary = await _invoiceService.GetTodaySalesSummaryAsync();

				// Get low stock products (5 or fewer items)
				var lowStockProducts = await _productService.GetLowStockProductsAsync(5);

				return Json(new
				{
					totalProducts = productSummary.totalProducts,
					totalStockValue = productSummary.totalStockValue,
					todayInvoices = salesSummary.invoiceCount,
					todaySales = salesSummary.totalAmount,
					lowStockProducts = lowStockProducts.Select(p => new
					{
						name = p.Name,
						quantityInStock = p.QuantityInStock,
						barcode = p.Barcode
					})
				});
			}
			catch (Exception ex)
			{
				// Return default values in case of error
				return Json(new
				{
					totalProducts = 0,
					totalStockValue = 0,
					todayInvoices = 0,
					todaySales = 0,
					lowStockProducts = new object[0]
				});
			}
		}
	}
}
