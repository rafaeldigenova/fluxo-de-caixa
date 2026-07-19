using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Outbox.Processor.Messaging;
using Outbox.Processor.Persistence;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

builder.Services.AddDbContext<CashFlowDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.Configure<RabbitMqOptions>(builder.Configuration.GetSection(RabbitMqOptions.SectionName));

builder.Services.AddSingleton<IRabbitMqPublisher>(sp =>
{
    var options = sp.GetRequiredService<IOptions<RabbitMqOptions>>();
    return RabbitMqPublisher.CreateAsync(options).GetAwaiter().GetResult();
});

builder.Services.AddHostedService<OutboxProcessor>();

var app = builder.Build();

await app.RunAsync();
