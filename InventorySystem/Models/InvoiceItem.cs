using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySystem.Models
{
	public class InvoiceItem
	{
		public int Id { get; set; }
		public int InvoiceId { get; set; }
		public int ProductId { get; set; }
		public int Quantity { get; set; }

		[Column(TypeName = "decimal(18,2)")]
		public decimal UnitPrice { get; set; }

		[Column(TypeName = "decimal(18,2)")]
		public decimal Subtotal { get; set; }

		public virtual Invoice Invoice { get; set; }
		public virtual Product Product { get; set; }
	}
}
