using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySystem.Models
{
	public class Product
	{
		public int Id { get; set; }

		[Required]
		[MaxLength(50)]
		public string Barcode { get; set; }

		[Required]
		[MaxLength(200)]
		public string Name { get; set; }

		[Required]
		[Column(TypeName = "decimal(18,2)")]
		public decimal Price { get; set; }

		public int QuantityInStock { get; set; }
		public DateTime CreatedAt { get; set; } = DateTime.Now;

		public virtual ICollection<InvoiceItem> InvoiceItems { get; set; }
	}
}
