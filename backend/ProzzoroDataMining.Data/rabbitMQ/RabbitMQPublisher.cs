using System.Text;
using System.Text.Json;
using ProzzoroDataMining.Data.rabbitMQ.interfaces;
using RabbitMQ.Client;

namespace ProzzoroDataMining.Data.rabbitMQ;

public class RabbitMQPublisher: IEventPublisher
{
    private readonly IConnection connection;

    public RabbitMQPublisher(IConnection connection)
    {
        this.connection = connection;
    }

    public async Task PublishAsync<T>(string queue, T message)
    {
        await using var channel = await connection.CreateChannelAsync();
        await channel.QueueDeclareAsync(queue, durable: true, exclusive: false, autoDelete: false);

        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));
        await channel.BasicPublishAsync(exchange: "", routingKey: queue, body: body);
    }
}