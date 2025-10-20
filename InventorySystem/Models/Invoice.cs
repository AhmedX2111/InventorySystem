using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventorySystem.Models
{
	public class Invoice
	{
		public int Id { get; set; }

		[Required]
		[MaxLength(50)]
		public string InvoiceNumber { get; set; }

		public DateTime Date { get; set; } = DateTime.Now;

		[Required]
		[Column(TypeName = "decimal(18,2)")]
		public decimal TotalAmount { get; set; }

		[Required]
		[MaxLength(100)]
		public string CashierName { get; set; }

		public virtual ICollection<InvoiceItem> InvoiceItems { get; set; }
	}
}
