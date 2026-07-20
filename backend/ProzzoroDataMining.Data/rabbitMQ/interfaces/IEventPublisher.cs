namespace ProzzoroDataMining.Data.rabbitMQ.interfaces;

public interface IEventPublisher
{
    Task PublishAsync<T>(string queue, T message);
}