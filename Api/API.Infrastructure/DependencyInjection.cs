using API.Domain.Interfaces.Repositories;
using API.Infrastructure.Persistence;
using API.Infrastructure.Persistence.Interceptors;
using API.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace API.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfigurationManager configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            services.AddScoped<AuditableEntityInterceptor>();
            services.AddScoped<DispatchDomainEventsInterceptor>();

            services.AddScoped<ICashTransactionRepository, CashTransactionRepository>();
            services.AddScoped<IOutboxRepository, OutboxRepository>();

            services.AddDbContext<CashFlowDbContext>((sp, options) =>
            {
                options.AddInterceptors(
                    sp.GetRequiredService<DispatchDomainEventsInterceptor>(),
                    sp.GetRequiredService<AuditableEntityInterceptor>());
                options.UseSqlServer(connectionString, opts =>
                    opts.CommandTimeout(300));
            });

            return services;
        }
    }
}
