using AutoMapper;
using CentroSantoTomas.Application.Dtos.Alumno;
using CentroSantoTomas.Domain.Entities;

namespace CentroSantoTomas.Application.Mappings.Profiles
{
	public class AlumnoProfile : Profile
	{
		public AlumnoProfile()
		{
			CreateMap<Alumno, AlumnoDto>();
			CreateMap<AlumnoCreateDto, Alumno>();
			CreateMap<AlumnoUpdateDto, Alumno>();
		}
	}
}
