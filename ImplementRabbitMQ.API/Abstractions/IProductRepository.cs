using ImplementRabbitMQ.API.Models;
namespace ImplementRabbitMQ.API.Abstractions
{
    public interface IProductRepository
    {
        Task<bool> CreateProduct(Products product);
    }
}
