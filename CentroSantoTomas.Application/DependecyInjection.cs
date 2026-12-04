using CentroSantoTomas.Application.Interfaces.Services;
using CentroSantoTomas.Application.Mappings;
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
			});

			services.AddScoped<IAlumnoService, AlumnoService>();

			return services;
		}
	}
}
