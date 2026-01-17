using ImplementRabbitMQ.API.Abstractions;
using ImplementRabbitMQ.API.DTOs;
using ImplementRabbitMQ.API.Settings;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace ImplementRabbitMQ.API.Services
{
    public class RabbitMQProducer : IRabbitMQProducer, IDisposable
    {
        public readonly RabbitMQSettings _settings;
        public readonly IConnection _connection;
        public readonly IModel _channel;
        public readonly ILogger<RabbitMQProducer> _logger;
        public RabbitMQProducer(ILogger<RabbitMQProducer> logger, IOptions<RabbitMQSettings> options)
        {
            _settings = options.Value;
            _logger = logger;
            var factory = new ConnectionFactory()
            {
                HostName = _settings.HostName,
                UserName = _settings.UserName,
                Password = _settings.Password,
                Port = _settings.Port,
                VirtualHost = _settings.VirtualHost
            };
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
            _channel.ExchangeDeclare(
                exchange: _settings.ProductExchange, 
                type: ExchangeType.Direct, 
                durable: true, 
                autoDelete: false, 
                arguments: null
             );
            _logger.LogInformation("RabbitMQ Producer is connected to RabbitMQ Server");

            _channel.QueueDeclare(
                queue: _settings.ProductQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            _channel.QueueBind(
                queue: _settings.ProductQueue,
                exchange: _settings.ProductExchange,
                routingKey: _settings.ProductRoutingKey,
                arguments: null
            );

        }
        public void Dispose()
        {
            _channel.Close();
            _channel.Dispose();
            _connection.Close();
            _connection.Dispose();
        }

        public void SendProductMessage(ProductsDTO product)
        {
            var message = System.Text.Json.JsonSerializer.Serialize(product);
            var body = System.Text.Encoding.UTF8.GetBytes(message);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;

            _channel.BasicPublish(
                exchange: _settings.ProductExchange,
                routingKey: _settings.ProductRoutingKey,
                basicProperties: properties,
                body: body
            );
        }
    }
}
