using ProzzoroDataMining.serviceExtension;
using ProzzoroDataMining.Services.Ingestion;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient();
builder.Services
    .AddConfigs(builder.Configuration)
    .AddDbInfrastructure(builder.Configuration)
    .AddRabbitMQ(builder.Configuration)
    .AddServices();

builder.Services.AddHostedService<AutoUpdater>();
builder.Services.AddHostedService<UpdateCaller>();

var host = builder.Build();
host.Run();