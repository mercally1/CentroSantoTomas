using AutoMapper;
using CentroSantoTomas.Application.Dtos;
using CentroSantoTomas.Application.Interfaces.Repositories;
using CentroSantoTomas.Application.Interfaces.Services;
using CentroSantoTomas.Application.Interfaces.UnitOfWork;
using CentroSantoTomas.Domain.Entities;

namespace CentroSantoTomas.Application.Services
{
	public class AlumnoService(IUnitOfWork unitOfWork, IAlumnoRepository alumnoRepository, IMapper mapper) : IAlumnoService
	{
		public async Task<IEnumerable<AlumnoDto>> GetAllAlumnosAsync()
		{
			var alumnos = await alumnoRepository.GetAllAlumnosAsync();
			return mapper.Map<IEnumerable<AlumnoDto>>(alumnos);
		}

		public async Task<AlumnoDto> GetAlumnoById(int id)
		{
			var alumno = await alumnoRepository.GetAlumnoById(id);
			if (alumno == null)
				return null;
			return mapper.Map<AlumnoDto>(id);
		}

		public async Task<AlumnoCreateDto> CreateAlumnoAsync(AlumnoDto alumnoDto)
		{
			var newAlumno = mapper.Map<Alumno>(alumnoDto);
			await alumnoRepository.AddAsync(newAlumno);

			var result = await unitOfWork.SaveChangesAsync();
			if(result <= 0)
				throw new Exception("Error al crear el alumno");

			return mapper.Map<AlumnoCreateDto>(newAlumno);
		}

		public async Task<bool> UpdateAlumnoAsync(int id, AlumnoUpdateDto alumnoUpdateDto)
		{
			var alumno = await alumnoRepository.GetAlumnoById(id);
			if (alumno == null)
				return false;

			mapper.Map(alumnoUpdateDto, alumno);
			
			alumno.DateUpdatedAt = DateTime.UtcNow;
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
