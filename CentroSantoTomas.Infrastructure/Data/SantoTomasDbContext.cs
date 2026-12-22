using CentroSantoTomas.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CentroSantoTomas.Infrastructure.Data
{
	public class SantoTomasDbContext : DbContext
	{
		public SantoTomasDbContext(DbContextOptions<SantoTomasDbContext> options)
			: base(options)
		{

		}

		public DbSet<Alumno> Alumnos { get; set; }

		public DbSet<Maestro> Maestros { get; set; }
	}
}
