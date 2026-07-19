using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using System.Text;

namespace API.Infrastructure.Messaging
{
    public class RabbitMqPublisher : IRabbitMqPublisher, IAsyncDisposable
    {
        private readonly IConnection _connection;
        private readonly IChannel _channel;
        private readonly string _exchange = "transaction";

        private RabbitMqPublisher(IConnection connection, IChannel channel, string exchange)
        {
            _connection = connection;
            _channel = channel;
            _exchange = exchange;
        }

        public static async Task<RabbitMqPublisher> CreateAsync(IOptions<RabbitMqOptions> options)
        {
            var factory = new ConnectionFactory { Uri = new Uri(options.Value.ConnectionString) };
            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();
            var exchange = options.Value.ExchangeName;

            await channel.ExchangeDeclareAsync(exchange, ExchangeType.Topic, durable: true);

            return new RabbitMqPublisher(connection, channel, exchange);
        }

        public async Task PublishAsync(string messageType, string payload, CancellationToken ct)
        {
            var body = Encoding.UTF8.GetBytes(payload);

            var props = new BasicProperties
            {
                Persistent = true,
                Type = messageType
            };

            await _channel.BasicPublishAsync(
                _exchange,
                routingKey: $"{_exchange}.{messageType.ToLowerInvariant()}",
                mandatory: false,
                basicProperties: props,
                body: body,
                cancellationToken: ct);
        }

        public async ValueTask DisposeAsync()
        {
            await _channel.DisposeAsync();
            await _connection.DisposeAsync();
        }
    }
}
