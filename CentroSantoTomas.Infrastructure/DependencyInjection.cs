using CentroSantoTomas.Infrastructure.Data;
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
			return services;
		}
	}
}
