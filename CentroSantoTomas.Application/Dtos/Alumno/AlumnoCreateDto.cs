using System.ComponentModel.DataAnnotations;

namespace CentroSantoTomas.Application.Dtos.Alumno
{
	public class AlumnoCreateDto
	{
		[Required]
		[StringLength(50)]
		[MaxLength(50)]
		public string? FirstName { get; set; }

		[Required]
		[StringLength(50)]
		[MaxLength(50)]
		public string? LastName { get; set; }

		[Required]
		[StringLength(10)]
		[MaxLength(10)]
		public string? Grade { get; set; }

		public DateTime DateCreatedAt { get; set; } = DateTime.Now;

		public DateTime DateUpdatedAt { get; set; } = DateTime.Now;
	}
}
