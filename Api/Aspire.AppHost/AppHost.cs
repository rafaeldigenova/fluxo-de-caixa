using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var rmq = builder.AddRabbitMQ("rabbitmq")
    .WithLifetime(ContainerLifetime.Persistent)
    .WithManagementPlugin();

builder.AddProject<Projects.API_Presentation>("api-presentation")
    .WithReference(rmq);

builder.AddProject<Projects.Consumer_ConsolidateBalance>("consolidate-balance-consumer")
    .WithReference(rmq);

builder.Build().Run();
