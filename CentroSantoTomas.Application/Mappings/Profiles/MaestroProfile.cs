using AutoMapper;
using CentroSantoTomas.Application.Dtos.Maestro;
using CentroSantoTomas.Domain.Entities;

namespace CentroSantoTomas.Application.Mappings.Profiles
{
	public class MaestroProfile : Profile
	{
		public MaestroProfile()
		{
			CreateMap<Maestro, MaestroDto>();
			CreateMap<MaestroCreateDto, Maestro>();
			CreateMap<MaestroUpdateDto, Maestro>();
		}
	}
}
