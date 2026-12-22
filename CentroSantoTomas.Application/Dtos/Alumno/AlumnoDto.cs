using System.ComponentModel.DataAnnotations;

namespace CentroSantoTomas.Application.Dtos.Alumno
{
	public class AlumnoDto
	{
		public int IdAlumno { get; set; }
		public string? FirstName { get; set; }
		public string? LastName { get; set; }
		public string? Grade { get; set; }
		public DateTime DateCreatedAt { get; set; } = DateTime.Now;
		public DateTime DateUpdatedAt { get; set; } = DateTime.Now;
	}
}
