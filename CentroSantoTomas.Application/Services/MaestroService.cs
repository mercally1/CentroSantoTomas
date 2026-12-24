using CentroSantoTomas.Application.Dtos.Maestro;
using CentroSantoTomas.Application.Interfaces.Repositories;
using CentroSantoTomas.Application.Interfaces.Services;
using CentroSantoTomas.Application.Interfaces.UnitOfWork;
using CentroSantoTomas.Application.Mappings.Maps;

namespace CentroSantoTomas.Application.Services
{
	public class MaestroService(IUnitOfWork unitOfWork, IMaestroRepository maestroRepository) : IMaestroService
	{
		public async Task<IEnumerable<MaestroDto>> GetAllMaestrosAsync()
		{
			var maestros = await maestroRepository.GetAllMaestrosAsync();
			return maestros.Select(maestro => MaestroMapper.ToDto(maestro)).ToList();
		}

		public async Task<MaestroDto> GetMaestroByIdAsync(int id)
		{
			var maestro = await maestroRepository.GetMaestroByIdAsync(id);
			if(maestro == null)
				return null;
			return MaestroMapper.ToDto(maestro);
		}

		public async Task<MaestroDto> CreateMaestroAsync(MaestroCreateDto maestroDto)
		{
			var maestro = MaestroMapper.ToEntity(maestroDto);
			await maestroRepository.AddMaestroAsync(maestro);

			var result = await unitOfWork.SaveChangesAsync();

			return MaestroMapper.ToDto(maestro);
		}

		public async Task<bool> UpdateMaestroAsync(int id, MaestroUpdateDto maestroUpdateDto)
		{
			var maestro = await maestroRepository.GetMaestroByIdAsync(id);
			if (maestro == null)
				return false;

			 MaestroMapper.UpdateFromDto(maestroUpdateDto, maestro);
			await maestroRepository.UpdateMaestroAsync(id, maestro);
			var result = await unitOfWork.SaveChangesAsync();
			return result > 0;
		}

		public async Task<bool> DeleteMaestroAsync(int id)
		{
			var maestro = await maestroRepository.GetMaestroByIdAsync(id);
			if (maestro == null)
				return false;

			await maestroRepository.DeleteMaestroAsync(maestro);
			var result = await unitOfWork.SaveChangesAsync();
			return result > 0;
		}
	}
}
