using InventorySystem.Models;

namespace InventorySystem.Repositories
{
	public interface IProductRepository : IRepository<Product>
	{
		Task<Product> GetByBarcodeAsync(string barcode);
		Task<bool> ExistsByBarcodeAsync(string barcode);
		Task<IEnumerable<Product>> GetLowStockAsync(int threshold = 10);
		Task<decimal> GetTotalStockValueAsync();
	}
}
