using CentroSantoTomas.Application.Dtos.Alumno;

namespace CentroSantoTomas.Application.Interfaces.Services
{
	public interface IAlumnoService
	{
		Task<IEnumerable<AlumnoDto>> GetAllAlumnosAsync();

		Task<AlumnoDto> GetAlumnoByIdAsync(int id);

	    Task<AlumnoDto> CreateAlumnoAsync(AlumnoCreateDto alumnoDto);

		Task<bool> UpdateAlumnoAsync(int id, AlumnoUpdateDto alumnoUpdateDto);

		Task<bool> DeleteAlumnoAsync(int id);
	}
}
