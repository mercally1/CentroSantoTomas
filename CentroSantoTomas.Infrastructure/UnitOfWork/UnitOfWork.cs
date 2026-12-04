using CentroSantoTomas.Application.Interfaces.UnitOfWork;
using CentroSantoTomas.Infrastructure.Data;

namespace CentroSantoTomas.Infrastructure.UnitOfWork
{
	public class UnitOfWork(SantoTomasDbContext context) : IUnitOfWork
	{
		public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return await context.SaveChangesAsync(cancellationToken);
		}
	}
}
