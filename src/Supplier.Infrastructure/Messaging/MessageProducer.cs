using RabbitMQ.Client;
using Supplier.Domain.IntegrationEvents;
using Supplier.Domain.Interfaces;
using System.Text;
using System.Text.Json;

public class MessageProducer(IConnection connection) : IMessageProducer
{
    private readonly IConnection _connection = connection;

    public Task PublishAsync(TransactionIntegrationEvent message, CancellationToken cancellationToken)
    {
        using var channel = _connection.CreateModel();

        const string queueName = "CUSTOMER_QUEUE";

        channel.QueueDeclare(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;

        channel.BasicPublish(
            exchange: "",
            routingKey: queueName,
            basicProperties: properties,
            body: body);

        return Task.CompletedTask;
    }
}