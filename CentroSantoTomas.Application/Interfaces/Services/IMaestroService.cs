using CentroSantoTomas.Application.Dtos.Maestro;

namespace CentroSantoTomas.Application.Interfaces.Services
{
	public interface IMaestroService
	{
		Task<IEnumerable<MaestroDto>> GetAllMaestrosAsync();
		 
		Task<MaestroDto> GetMaestroByIdAsync(int id);

		Task<MaestroDto> CreateMaestroAsync(MaestroCreateDto maestroDto);

		Task<bool> UpdateMaestroAsync(int id, MaestroUpdateDto maestroUpdateDto);

		Task<bool> DeleteMaestroAsync(int id);
	}
}
