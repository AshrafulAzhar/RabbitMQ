
using ImplementRabbitMQ.API.Abstractions;
using ImplementRabbitMQ.API.Settings;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Collections;

namespace ImplementRabbitMQ.API.Services
{
    public class RabbitMQConsumer : BackgroundService
    {
        public readonly IServiceProvider _serviceProvider;
        public readonly ILogger<RabbitMQConsumer> _logger;
        public readonly RabbitMQSettings _settings;
        public readonly IConnection _connection;
        public readonly IModel _channel;
        public RabbitMQConsumer(ILogger<RabbitMQConsumer> logger, IServiceProvider serviceProvider, IOptions<RabbitMQSettings> options)
        {
            _settings = options.Value;
            _logger = logger;
            _serviceProvider = serviceProvider;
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
            _logger.LogInformation("RabbitMQ Consumer is connected to RabbitMQ Server");

            _channel.ExchangeDeclare(
                exchange: _settings.ProductExchange,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                arguments: null
             );

            _channel.QueueDeclare(
                queue: _settings.ProductQueue,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            _channel.QueueBind(_channel.QueueDeclare().QueueName,
                _settings.ProductExchange,
                _settings.ProductRoutingKey,
                null);
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            stoppingToken.ThrowIfCancellationRequested();

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += (ch, ea) =>
            {
                var content = System.Text.Encoding.UTF8.GetString(ea.Body.ToArray());
                _logger.LogInformation($"New Product Created: {content}");
                using (var scope = _serviceProvider.CreateScope())
                {
                    var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
                    var productDto = System.Text.Json.JsonSerializer.Deserialize<DTOs.ProductsDTO>(content);
                    if (productDto != null)
                    {
                        var result = productService.ProcessCreateProduct(productDto).GetAwaiter().GetResult();
                        if (result)
                        {
                            _logger.LogInformation("Product saved to database successfully.");
                        }
                        else
                        {
                            _logger.LogError("Failed to save product to database.");
                        }
                    }
                }
                
            };
            _channel.BasicConsume(
                    queue: _settings.ProductQueue,
                    autoAck: false,
                    consumer: consumer);


            return Task.CompletedTask;
        }

        public override void Dispose()
        {
            _channel.Close();
            _channel.Dispose();
            _connection.Close();
            _connection.Dispose();
            base.Dispose();
        }
    }
}
