using Consumer.ConsolidateBalance.Persistence;
using Consumer.ConsolidateBalance.Persistence.Repositories;
using JasperFx;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Messages;
using Wolverine;
using Wolverine.RabbitMQ;
using Wolverine.EntityFrameworkCore;
using Wolverine.SqlServer;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;

builder.Services.AddDbContext<CashFlowReportingDbContext>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddScoped<DailyConsolidateRepository>();

builder.UseWolverine(opts =>
{
    opts.UseRuntimeCompilation();

    opts.UseRabbitMq(new Uri(builder.Configuration.GetConnectionString("rabbitmq")!))
        .AutoProvision()
        .BindExchange("transactions", ExchangeType.Topic)
        .ToQueue("transactions","transactions.#");

    opts.ListenToRabbitQueue("transactions")
        .PreFetchCount(1)
        .ListenerCount(1)
        .UseDurableInbox()
        .DefaultIncomingMessage<CashTransactionCreatedIntegrationMessage>();

    opts.PersistMessagesWithSqlServer(connectionString, "wolverine");

    opts.UseEntityFrameworkCoreTransactions();

    opts.Policies.UseDurableLocalQueues();

    opts.Policies.AutoApplyTransactions();
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CashFlowReportingDbContext>();
    db.Database.Migrate();
}

//await app.RunAsync();
await app.RunJasperFxCommands(args);