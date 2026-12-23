using System.ComponentModel.DataAnnotations;

namespace CentroSantoTomas.Domain.Entities
{
	public class Maestro
	{
		[Key]
		public int IdMaestro { get; set; }
		
		[Required]
		[MaxLength(100)]
		public string FirstName { get; set; } = string.Empty;

		[Required]
		[MaxLength(100)]
		public string LastName { get; set; } = string.Empty;

		[Required]
		[MaxLength(100)]
		public string Email { get; set; } = string.Empty;

		[Required]
		[MaxLength(15)]
		public string PhoneNumber { get; set; } = string.Empty;	

		[Required]
		[MaxLength(200)]			
		public string  Address { get; set; } = string.Empty;

		[Required]
		public DateTime BirthDate { get; set; }

		[Required]
		[MaxLength(10)]
		public string Gender { get; set; } = string.Empty;

		[Required]
		[MaxLength(50)]
		public string AssignedSubject { get; set; } = string.Empty;

		public DateTime DateCreatedAt { get; set; } = DateTime.Now;

		public DateTime DateUpdatedAt { get; set; } = DateTime.Now;
	}
}
