using CentroSantoTomas.Domain.Entities;

namespace CentroSantoTomas.Application.Interfaces.Repositories
{
	public interface IAlumnoRepository
	{
		Task<IEnumerable<Alumno>> GetAllAsync();

		Task<Alumno?> GetByIdAsync(int id);

		Task AddAsync(Alumno alumno);

		Task UpdateAsync(Alumno alumno);

		Task DeleteAsync(Alumno alumno);
		Task GetAllAlumnosAsync();
	}
}
