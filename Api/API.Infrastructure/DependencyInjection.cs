using API.Domain.Interfaces.Repositories;
using API.Infrastructure.Persistence;
using API.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace API.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfigurationManager configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<CashFlowDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<ICashTransactionRepository, CashTransactionRepository>();
            return services;
        }

    }
}
