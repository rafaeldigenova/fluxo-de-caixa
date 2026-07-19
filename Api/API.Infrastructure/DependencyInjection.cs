using API.Domain.Interfaces.Repositories;
using API.Infrastructure.Messaging;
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
            services.Configure<RabbitMqOptions>(configuration.GetSection(RabbitMqOptions.SectionName));

            services.AddScoped<AuditableEntityInterceptor>();
            services.AddScoped<DispatchDomainEventsInterceptor>();

            services.AddScoped<ICashTransactionRepository, CashTransactionRepository>();
            services.AddScoped<IOutboxRepository, OutboxRepository>();

            services.AddDbContext<CashFlowDbContext>((sp, options) =>
            {
                options.AddInterceptors(
                    sp.GetRequiredService<DispatchDomainEventsInterceptor>(),
                    sp.GetRequiredService<AuditableEntityInterceptor>());
                options.UseSqlServer(connectionString);
            });

            services.AddSingleton<IRabbitMqPublisher>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<RabbitMqOptions>>();
                return RabbitMqPublisher.CreateAsync(options).GetAwaiter().GetResult();
            });

            services.AddHostedService<OutboxProcessor>();

            return services;
        }
    }
}
