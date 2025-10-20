using System.ComponentModel.DataAnnotations;

namespace InventorySystem.Models
{
	public class SystemLog
	{
		public int Id { get; set; }

		[Required]
		[MaxLength(100)]
		public string Action { get; set; }

		[Required]
		[MaxLength(100)]
		public string User { get; set; }

		public DateTime Date { get; set; } = DateTime.Now;

		[MaxLength(500)]
		public string Details { get; set; }
	}
}
