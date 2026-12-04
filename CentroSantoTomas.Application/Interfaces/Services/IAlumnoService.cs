using CentroSantoTomas.Application.Dtos;

namespace CentroSantoTomas.Application.Interfaces.Services
{
	public interface IAlumnoService
	{
		Task<IEnumerable<AlumnoDto>> GetAllAlumnosAsync();

		Task<AlumnoDto> GetAlumnoById(int id);

	    Task<AlumnoCreateDto> CreateAlumnoAsync(AlumnoDto alumnoDto);

		Task<bool> UpdateAlumnoAsync(int id, AlumnoUpdateDto alumnoUpdateDto);

		Task<bool> DeleteAlumnoAsync(int id);
	}
}
