using SRInkyGhost.Core.Entities;
using SRInkyGhost.Core.Interfaces.Repositories;

namespace SRInkyGhost.DAL.UnitOfWork
{
	public interface IUnitOfWork : IDisposable
	{
		IGenericRepository<T> genericRepository<T>() where T : BaseEntity;
		Task<int> SaveChangesAsync();

	}
}
