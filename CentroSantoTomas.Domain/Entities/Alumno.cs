using System.ComponentModel.DataAnnotations;

namespace CentroSantoTomas.Domain.Entities
{
	public class Alumno
	{
		[Key]
		public int IdAlumno { get; set; }

		[Required]
		[MaxLength(50)]
		public string? FirstName { get; set; }

		[Required]
		[MaxLength(50)]
		public string? LastName { get; set; }

		[Required]
		[MaxLength(10)]
		public string? Grade { get; set; }

		public DateTime DateCreatedAt { get; set; } = DateTime.Now;

		public DateTime DateUpdatedAt { get; set; } = DateTime.Now;
	}
}
