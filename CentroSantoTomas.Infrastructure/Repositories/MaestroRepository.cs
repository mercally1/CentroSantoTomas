using CentroSantoTomas.Application.Interfaces.Repositories;
using CentroSantoTomas.Domain.Entities;
using CentroSantoTomas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CentroSantoTomas.Infrastructure.Repositories
{
	public class MaestroRepository(SantoTomasDbContext context) : IMaestroRepository
	{	  
		public async Task<IEnumerable<Maestro>> GetAllMaestrosAsync()
		{
			return await context.Maestros.ToListAsync();
		}

		public Task<Maestro> GetMaestroByIdAsync(int id)
		{
			return context.Maestros.FirstOrDefaultAsync(m => m.IdMaestro == id);
		}

		public async Task AddMaestroAsync(Maestro maestro)
		{
			await context.Maestros.AddAsync(maestro);
		}

		public Task UpdateMaestroAsync(int id, Maestro maestro)
		{
			return Task.CompletedTask;
		}
		public Task DeleteMaestroAsync(Maestro maestro)
		{
			context.Maestros.Remove(maestro);
			return Task.CompletedTask;
		}	 	
	}
}
