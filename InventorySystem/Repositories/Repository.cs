using InventorySystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Linq.Expressions;

namespace InventorySystem.Repositories
{
	public class Repository<T> : IRepository<T> where T : class
	{
		protected readonly ApplicationDbContext _context;
		protected readonly DbSet<T> _dbSet;

		public Repository(ApplicationDbContext context)
		{
			_context = context;
			_dbSet = context.Set<T>();
		}

		public virtual async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
		public virtual async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();

		public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
			=> await _dbSet.Where(predicate).ToListAsync();

		public virtual async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
		public virtual async Task UpdateAsync(T entity) => _dbSet.Update(entity);
		public virtual async Task DeleteAsync(T entity) => _dbSet.Remove(entity);
		public virtual async Task SaveAsync() => await _context.SaveChangesAsync();
		// Add transaction method
		public virtual async Task<IDbContextTransaction> BeginTransactionAsync()
			=> await _context.Database.BeginTransactionAsync();
	}
}
