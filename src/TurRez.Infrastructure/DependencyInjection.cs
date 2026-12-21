using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TurRez.Application.Interfaces;
using TurRez.Infrastructure.Persistence;
using TurRez.Infrastructure.Services;

namespace TurRez.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddScoped<IOtelServisi, EfOtelServisi>();
            services.AddDbContext<TurRezDbContext>(options => options.UseSqlServer(connectionString));

            return services;
        }
    }
}
