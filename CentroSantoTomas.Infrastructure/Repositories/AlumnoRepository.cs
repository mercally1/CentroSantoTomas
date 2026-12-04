using CentroSantoTomas.Application.Interfaces.Repositories;
using CentroSantoTomas.Domain.Entities;
using CentroSantoTomas.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CentroSantoTomas.Infrastructure.Repositories
{
	public class AlumnoRepository(SantoTomasDbContext context) : IAlumnoRepository
	{
		public async Task<IEnumerable<Alumno>> GetAllAlumnosAsync()
		{ 
			return await context.Alumnos.ToListAsync();
		}

		public async Task<Alumno?> GetAlumnoById(int id)
		{
			return await context.Alumnos.FirstOrDefaultAsync(a => a.IdAlumno == id);
		}

		public async Task AddAsync(Alumno alumno)
		{
			await context.Alumnos.AddAsync(alumno);
		}

		public Task UpdateAsync(Alumno alumno)
		{
			context.Alumnos.Update(alumno);
			return  Task.CompletedTask;

		}

		public Task DeleteAsync(Alumno alumno)
		{
			context.Alumnos.Remove(alumno);
			return Task.CompletedTask;
		}

	}
}
