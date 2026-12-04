using CentroSantoTomas.Application.Dtos;
using CentroSantoTomas.Domain.Entities;

namespace CentroSantoTomas.Application.Interfaces.Services
{
	public interface IAlumnoService
	{
		Task<IEnumerable<Alumno>> GetAllAlumnosAsync();

		Task<AlumnoDto> GetAlumnoById(int id);

	    Task<AlumnoCreateDto> CreateAlumnoAsync(AlumnoDto alumnoDto);

		Task<bool> UpdateAlumnoAsync(int id, AlumnoDto alumnoDto);

		Task<bool> DeleteAlumnoAsync(int id);
	}
}
