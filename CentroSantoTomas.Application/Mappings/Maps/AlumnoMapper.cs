using CentroSantoTomas.Application.Dtos.Alumno;
using CentroSantoTomas.Domain.Entities;

namespace CentroSantoTomas.Application.Mappings.Maps
{
	public static class AlumnoMapper
	{
		public static AlumnoDto ToDto(Alumno alumno)
		{
			return new AlumnoDto
			{
				IdAlumno = alumno.IdAlumno,
				FirstName = alumno.FirstName,
				LastName = alumno.LastName,
				Grade = alumno.Grade,
				DateCreatedAt = alumno.DateCreatedAt,
				DateUpdatedAt = alumno.DateUpdatedAt
			};
		}

		public static Alumno ToEntity(AlumnoCreateDto alumno)
		{
			return new Alumno
			{
				FirstName = alumno.FirstName,
				LastName = alumno.LastName,
				Grade = alumno.Grade,
				DateCreatedAt = alumno.DateCreatedAt,
				DateUpdatedAt = alumno.DateUpdatedAt
			};
		}

		public static void UpdateFromDto(AlumnoUpdateDto dto, Alumno alumno)
		{
			alumno.FirstName = dto.FirstName;
			alumno.LastName = dto.LastName;
			alumno.Grade = dto.Grade;
			alumno.DateUpdatedAt = DateTime.UtcNow;
		}
	}
}