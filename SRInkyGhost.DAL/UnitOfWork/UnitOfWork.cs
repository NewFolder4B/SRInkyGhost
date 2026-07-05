using SRInkyGhost.Core.Entities;
using SRInkyGhost.Core.Interfaces.Repositories;
using SRInkyGhost.DAL.DbContexts;
using SRInkyGhost.DAL.Repository;

namespace SRInkyGhost.DAL.UnitOfWork
{
	public class UnitOfWork : IUnitOfWork
	{
		private readonly SRInkyGhostDbContext _context;
		private readonly Dictionary<Type, Object> _repositories = new();


		public UnitOfWork(SRInkyGhostDbContext context) => _context = context;

		public IGenericRepository<T> genericRepository<T>() where T : BaseEntity
		{
			var type = typeof(T);
			if (!_repositories.ContainsKey(type))
			{
				var repository = new GenericRepository<T>(_context);
				_repositories[type] = repository;
			}
			return (IGenericRepository<T>)_repositories[type];
		}

		public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
		public void Dispose() => _context.Dispose();
	}
}
