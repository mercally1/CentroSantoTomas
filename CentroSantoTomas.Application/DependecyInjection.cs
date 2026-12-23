using CentroSantoTomas.Application.Interfaces.Services;
using CentroSantoTomas.Application.Mappings.Profiles;
using CentroSantoTomas.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CentroSantoTomas.Application
{
	public static class DependecyInjection
	{
		public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
		{
			services.AddAutoMapper( csg =>
			{
				csg.AddProfile<AlumnoProfile>();
				csg.AddProfile<MaestroProfile>();
			});

			services.AddScoped<IAlumnoService, AlumnoService>();
			services.AddScoped<IMaestroService, MaestroService>();

			return services;
		}
	}
}
