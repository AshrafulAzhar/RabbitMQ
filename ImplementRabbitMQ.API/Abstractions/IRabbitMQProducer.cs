using ImplementRabbitMQ.API.DTOs;

namespace ImplementRabbitMQ.API.Abstractions
{
    public interface IRabbitMQProducer
    {
        void SendProductMessage(ProductsDTO product);
    }
}
