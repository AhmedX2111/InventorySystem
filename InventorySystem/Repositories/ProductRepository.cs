using InventorySystem.Data;
using InventorySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace InventorySystem.Repositories
{
	public class ProductRepository : Repository<Product>, IProductRepository
	{
		public ProductRepository(ApplicationDbContext context) : base(context) { }

		public async Task<Product> GetByBarcodeAsync(string barcode)
			=> await _dbSet.FirstOrDefaultAsync(p => p.Barcode == barcode);

		public async Task<bool> ExistsByBarcodeAsync(string barcode)
			=> await _dbSet.AnyAsync(p => p.Barcode == barcode);

		public async Task<IEnumerable<Product>> GetLowStockAsync(int threshold = 10)
			=> await _dbSet.Where(p => p.QuantityInStock <= threshold).ToListAsync();

		public async Task<decimal> GetTotalStockValueAsync()
			=> await _dbSet.SumAsync(p => p.QuantityInStock * p.Price);
	}
}
