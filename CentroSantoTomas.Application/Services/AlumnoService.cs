using AutoMapper;
using CentroSantoTomas.Application.Dtos;
using CentroSantoTomas.Application.Interfaces.Repositories;
using CentroSantoTomas.Application.Interfaces.Services;
using CentroSantoTomas.Application.Interfaces.UnitOfWork;
using CentroSantoTomas.Application.Mappings;
using CentroSantoTomas.Domain.Entities;

namespace CentroSantoTomas.Application.Services
{
	public class AlumnoService(IUnitOfWork unitOfWork, IAlumnoRepository alumnoRepository, IMapper mapper) : IAlumnoService
	{
		public async Task<IEnumerable<AlumnoDto>> GetAllAlumnosAsync()
		{
			var alumnos = await alumnoRepository.GetAllAlumnosAsync();
			//return mapper.Map<IEnumerable<AlumnoDto>>(alumnos);
			return alumnos.Select(alumno => AlumnoMapper.ToDto(alumno)).ToList();		
		}

		public async Task<AlumnoDto> GetAlumnoById(int id)
		{
			var alumno = await alumnoRepository.GetAlumnoById(id);
			if (alumno == null)
				return null;
			return AlumnoMapper.ToDto(alumno);
		}

		public async Task<AlumnoDto> CreateAlumnoAsync(AlumnoCreateDto alumnoDto)
		{
			var newAlumno = AlumnoMapper.ToEntity(alumnoDto);
			await alumnoRepository.AddAsync(newAlumno);

			var result = await unitOfWork.SaveChangesAsync();
			if(result <= 0)
				throw new Exception("Error al crear el alumno");

			return AlumnoMapper.ToDto(newAlumno);
		}

		public async Task<bool> UpdateAlumnoAsync(int id, AlumnoUpdateDto alumnoUpdateDto)
		{
			var alumno = await alumnoRepository.GetAlumnoById(id);
			if (alumno == null)
				return false;

			AlumnoMapper.UpdateFromDto(alumnoUpdateDto, alumno);
			await alumnoRepository.UpdateAsync(alumno);
			var result = await unitOfWork.SaveChangesAsync();

			return result > 0;
		}

		public async Task<bool> DeleteAlumnoAsync(int id)
		{
			var deleteAlumno = await alumnoRepository.GetAlumnoById(id);
			if (deleteAlumno == null)
				return false;
			await alumnoRepository.DeleteAsync(deleteAlumno);
			var result = await unitOfWork.SaveChangesAsync();
			return result > 0;
		}
	}
}
