using InventorySystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace InventorySystem.Data
{
	public class ApplicationDbContext : DbContext
	{
		public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
		{
		}

		public DbSet<User> Users { get; set; }
		public DbSet<Product> Products { get; set; }
		public DbSet<Invoice> Invoices { get; set; }
		public DbSet<InvoiceItem> InvoiceItems { get; set; }
		public DbSet<SystemLog> SystemLogs { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			// Unique constraints
			modelBuilder.Entity<User>()
				.HasIndex(u => u.Username)
				.IsUnique();

			modelBuilder.Entity<Product>()
				.HasIndex(p => p.Barcode)
				.IsUnique();

			modelBuilder.Entity<Invoice>()
				.HasIndex(i => i.InvoiceNumber)
				.IsUnique();

			// Seed data
			modelBuilder.Entity<User>().HasData(
				new User { Id = 1, Username = "admin", Password = "admin", Role = "Admin" },
				new User { Id = 2, Username = "cashier", Password = "cashier", Role = "Cashier" }
			);

			// Sample products
			modelBuilder.Entity<Product>().HasData(
				new Product { Id = 1, Barcode = "TOY001", Name = "Lego Classic Set", Price = 29.99m, QuantityInStock = 50 },
				new Product { Id = 2, Barcode = "TOY002", Name = "Barbie Doll", Price = 19.99m, QuantityInStock = 30 },
				new Product { Id = 3, Barcode = "TOY003", Name = "Remote Control Car", Price = 39.99m, QuantityInStock = 20 },
				new Product { Id = 4, Barcode = "TOY004", Name = "Puzzle Game", Price = 14.99m, QuantityInStock = 40 }
			);

			// Configure relationships
			modelBuilder.Entity<Invoice>()
				.HasMany(i => i.InvoiceItems)
				.WithOne(ii => ii.Invoice)
				.HasForeignKey(ii => ii.InvoiceId)
				.OnDelete(DeleteBehavior.Cascade);

			modelBuilder.Entity<InvoiceItem>()
				.HasOne(ii => ii.Product)
				.WithMany(p => p.InvoiceItems)
				.HasForeignKey(ii => ii.ProductId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
