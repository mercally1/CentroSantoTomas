using Microsoft.Extensions.DependencyInjection;

namespace CentroSantoTomas.Application
{
	public static class DependecyInjection
	{
		public static IServiceCollection AddApplicationDependencies(this IServiceCollection services)
		{
			return services;
		}
	}
}
