using Microsoft.Extensions.DependencyInjection;

namespace CentroSantoTomas.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructureDependencies(this IServiceCollection services)
		{
			return services;
		}
	}
}
