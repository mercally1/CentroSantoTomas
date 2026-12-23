using CentroSantoTomas.Application.Interfaces.Repositories;
using CentroSantoTomas.Application.Interfaces.UnitOfWork;
using CentroSantoTomas.Infrastructure.Data;
using CentroSantoTomas.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSantoTomas.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructureDependencies(
		this IServiceCollection services,
		IConfiguration configuration)
		{
			// Register DbContext

			services.AddDbContext<SantoTomasDbContext>(options =>
			{
				options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
			});

			services.AddScoped<IAlumnoRepository, AlumnoRepository>();
			services.AddScoped<IMaestroRepository, MaestroRepository>();

			services.AddScoped<IUnitOfWork, UnitOfWork>();

			return services;
		}
	}
}
