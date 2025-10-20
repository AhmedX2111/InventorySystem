using InventorySystem.Models;

namespace InventorySystem.Services
{
	public interface IProductService
	{
		Task<IEnumerable<Product>> GetAllProductsAsync();
		Task<Product> GetProductByIdAsync(int id);
		Task<Product> GetProductByBarcodeAsync(string barcode);
		Task<bool> AddProductAsync(Product product);
		Task<bool> UpdateProductAsync(Product product);
		Task<bool> DeleteProductAsync(int id);
		Task<(int totalProducts, decimal totalStockValue)> GetInventorySummaryAsync();
		Task<bool> UpdateStockAsync(int productId, int quantityChange);
		Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold = 5);
	}
}
