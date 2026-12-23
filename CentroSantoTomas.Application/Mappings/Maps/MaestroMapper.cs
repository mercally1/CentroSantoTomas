using CentroSantoTomas.Application.Dtos.Maestro;
using CentroSantoTomas.Domain.Entities;
using System.Net;
using System.Reflection;

namespace CentroSantoTomas.Application.Mappings.Maps
{
	public static class MaestroMapper
	{
		  public static MaestroDto ToDto(Maestro maestro)
		{
			return new MaestroDto
			{
				IdMaestro = maestro.IdMaestro,
				FirstName = maestro.FirstName,
				LastName = maestro.LastName,
				Email = maestro.Email,
				PhoneNumber = maestro.PhoneNumber,
				Address = maestro.Address,
				BirthDate = maestro.BirthDate,
				Gender = maestro.Gender,
				AssignedSubject = maestro.AssignedSubject,
				DateCreatedAt = maestro.DateCreatedAt,
				DateUpdatedAt = maestro.DateUpdatedAt
			};
		}
		public static Maestro ToEntity(MaestroCreateDto maestro)
		{
			return new Maestro
			{
				FirstName = maestro.FirstName,
				LastName = maestro.LastName,
				Email = maestro.Email,
				PhoneNumber = maestro.PhoneNumber,
				Address = maestro.Address,
				BirthDate = maestro.BirthDate,
				Gender = maestro.Gender,
				AssignedSubject = maestro.AssignedSubject,
				DateCreatedAt = maestro.DateCreatedAt,
				DateUpdatedAt = maestro.DateUpdatedAt
			};
		}
		public static void UpdateFromDto(MaestroUpdateDto dto, Maestro maestro)
		{
			maestro.FirstName = dto.FirstName;
			maestro.LastName = dto.LastName;
			maestro.Email = dto.Email;
			maestro.PhoneNumber = dto.PhoneNumber;
			maestro.Address = dto.Address;
			maestro.BirthDate = dto.BirthDate;
			maestro.Gender = dto.Gender;
			maestro.AssignedSubject = dto.AssignedSubject;
			maestro.DateUpdatedAt = DateTime.UtcNow;
		}
	}
}
