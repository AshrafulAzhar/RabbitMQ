namespace ImplementRabbitMQ.API.Settings
{
    public class RabbitMQSettings
    {
        public string HostName { get; set; } = "localhost";
        public string UserName { get; set; } = "guest";
        public string Password { get; set; } = "guest";
        public int Port { get; set; } = 5672;
        public string VirtualHost { get; set; } = "/";
        public string ProductQueue { get; set; } = "product_queue";
        public string ProductExchange { get; set; } = "product_exchange";
        public string ProductRoutingKey { get; set; } = "product_routing_key";
    }
}
