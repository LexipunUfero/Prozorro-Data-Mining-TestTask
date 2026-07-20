using System.Text;
using System.Text.Json;
using ProzzoroDataMining.Services.Ingestion.services.intefaces;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ProzzoroDataMining.Services.Ingestion;

public class UpdateCaller : BackgroundService
{
    private readonly ILogger<AutoUpdater> _logger;
    private readonly IConnection connection;
    private readonly IServiceProvider serviceProvider;
    private IChannel channel;

    public UpdateCaller(ILogger<AutoUpdater> logger,
        IConnection connection,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        this.connection = connection;
        this.serviceProvider = serviceProvider;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(queue: "tender-loader-load",
            durable: true, exclusive: false, autoDelete: false,
            cancellationToken: cancellationToken);

        await base.StartAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new AsyncEventingBasicConsumer(channel);
        
        consumer.ReceivedAsync += async (model, ea) =>
        {
            try
            {
                using var scope = serviceProvider.CreateScope();
                var handler = scope.ServiceProvider.GetRequiredService<IDataIngestionService>();
                await handler.LoadData();

                await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            }
            catch (Exception)
            {
                await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
            }
        };

        await channel.BasicConsumeAsync(queue: "tender-loader-load", autoAck: false, consumer: consumer,
            cancellationToken: stoppingToken);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (channel != null)
        {
            await channel.CloseAsync(cancellationToken);
        }

        await base.StopAsync(cancellationToken);
    }
}