namespace CentroSantoTomas.Application.Dtos.Maestro
{
	public class MaestroDto
	{
		
		public int IdMaestro { get; set; }

		public string FirstName { get; set; } = string.Empty;

		public string LastName { get; set; } = string.Empty;

		public string Email { get; set; } = string.Empty;

		public string PhoneNumber { get; set; } = string.Empty;

		public string Address { get; set; } = string.Empty;

		public DateTime BirthDate { get; set; }

		public string Gender { get; set; } = string.Empty;

		public string AssignedSubject { get; set; } = string.Empty;

		public DateTime DateCreatedAt { get; set; } = DateTime.Now;

		public DateTime DateUpdatedAt { get; set; } = DateTime.Now;
	}
}
