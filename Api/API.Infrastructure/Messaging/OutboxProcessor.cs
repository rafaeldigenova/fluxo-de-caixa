using API.Domain.Interfaces.Repositories;
using API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading;

namespace API.Infrastructure.Messaging
{
    public class OutboxProcessor : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IRabbitMqPublisher _rabbitMqPublisher;
        public OutboxProcessor(IRabbitMqPublisher rabbitMqPublisher, IServiceScopeFactory scopeFactory)
        {
            _rabbitMqPublisher = rabbitMqPublisher;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<CashFlowDbContext>();

                var outboxMessages = await context.OutboxMessages
                        .Where(m => m.ProcessedAtUtc == null)
                        .OrderBy(m => m.CreatedAtUtc)
                        .Take(20)
                        .ToListAsync(stoppingToken);

                foreach (var message in outboxMessages)
                {
                    try
                    {
                        await _rabbitMqPublisher.PublishAsync(message.Type, message.Payload, stoppingToken);
                        message.ProcessedAtUtc = DateTime.UtcNow;
                    }
                    catch (Exception ex)
                    {
                        // Log the exception and continue processing other messages
                        Console.WriteLine($"Error processing message {message.Id}: {ex.Message}");
                    }
                }
                await context.SaveChangesAsync(stoppingToken);
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken); // Adjust the delay as needed
            }
        }
    }
}
