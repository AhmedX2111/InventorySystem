using InventorySystem.Models;
using InventorySystem.Repositories;

namespace InventorySystem.Services
{
	public class ProductService : IProductService
	{
		private readonly IProductRepository _productRepository;
		private readonly ISystemLogService _logService;

		public ProductService(IProductRepository productRepository, ISystemLogService logService)
		{
			_productRepository = productRepository;
			_logService = logService;
		}

		public async Task<IEnumerable<Product>> GetAllProductsAsync()
			=> await _productRepository.GetAllAsync();

		public async Task<Product> GetProductByIdAsync(int id)
			=> await _productRepository.GetByIdAsync(id);

		public async Task<Product> GetProductByBarcodeAsync(string barcode)
			=> await _productRepository.GetByBarcodeAsync(barcode);

		public async Task<bool> AddProductAsync(Product product)
		{
			try
			{
				if (await _productRepository.ExistsByBarcodeAsync(product.Barcode))
					return false;

				await _productRepository.AddAsync(product);
				await _productRepository.SaveAsync();

				await _logService.LogAsync("ProductAdded", $"Product {product.Name} added");
				return true;
			}
			catch
			{
				return false;
			}
		}

		public async Task<bool> UpdateProductAsync(Product product)
		{
			try
			{
				var existing = await _productRepository.GetByIdAsync(product.Id);
				if (existing == null) return false;

				// Check barcode uniqueness
				if (existing.Barcode != product.Barcode &&
					await _productRepository.ExistsByBarcodeAsync(product.Barcode))
					return false;

				existing.Name = product.Name;
				existing.Barcode = product.Barcode;
				existing.Price = product.Price;
				existing.QuantityInStock = product.QuantityInStock;

				await _productRepository.UpdateAsync(existing);
				await _productRepository.SaveAsync();

				await _logService.LogAsync("ProductUpdated", $"Product {product.Name} updated");
				return true;
			}
			catch
			{
				return false;
			}
		}

		public async Task<bool> DeleteProductAsync(int id)
		{
			try
			{
				var product = await _productRepository.GetByIdAsync(id);
				if (product == null) return false;

				await _productRepository.DeleteAsync(product);
				await _productRepository.SaveAsync();

				await _logService.LogAsync("ProductDeleted", $"Product {product.Name} deleted");
				return true;
			}
			catch
			{
				return false;
			}
		}

		public async Task<(int totalProducts, decimal totalStockValue)> GetInventorySummaryAsync()
		{
			var products = await _productRepository.GetAllAsync();
			var totalProducts = products.Count();
			var totalStockValue = await _productRepository.GetTotalStockValueAsync();

			return (totalProducts, totalStockValue);
		}

		public async Task<bool> UpdateStockAsync(int productId, int quantityChange)
		{
			try
			{
				var product = await _productRepository.GetByIdAsync(productId);
				if (product == null) return false;

				var newQuantity = product.QuantityInStock + quantityChange;
				if (newQuantity < 0) return false; // Prevent negative stock

				product.QuantityInStock = newQuantity;
				await _productRepository.UpdateAsync(product);
				await _productRepository.SaveAsync();

				return true;
			}
			catch
			{
				return false;
			}
		}

		public async Task<IEnumerable<Product>> GetLowStockProductsAsync(int threshold = 5)
		{
			var products = await _productRepository.GetAllAsync();
			return products.Where(p => p.QuantityInStock <= threshold)
						  .OrderBy(p => p.QuantityInStock);
		}
	}
}
