using System.ComponentModel.DataAnnotations;

namespace InventorySystem.Models
{
	public class User
	{
		public int Id { get; set; }

		[Required]
		[MaxLength(50)]
		public string Username { get; set; }

		[Required]
		[MaxLength(100)]
		public string Password { get; set; }

		[Required]
		[MaxLength(20)]
		public string Role { get; set; } // Admin, Cashier

		public DateTime CreatedAt { get; set; } = DateTime.Now;
	}
}
