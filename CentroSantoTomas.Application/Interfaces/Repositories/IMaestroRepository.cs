using CentroSantoTomas.Domain.Entities;

namespace CentroSantoTomas.Application.Interfaces.Repositories
{
	public interface IMaestroRepository
	{
		Task<IEnumerable<Maestro>> GetAllMaestrosAsync();
		 
		Task<Maestro> GetMaestroByIdAsync(int id);

		Task AddMaestroAsync(Maestro maestro);

		Task UpdateMaestroAsync(int id, Maestro maestro);

		Task DeleteMaestroAsync(Maestro maestro);
	}
}
