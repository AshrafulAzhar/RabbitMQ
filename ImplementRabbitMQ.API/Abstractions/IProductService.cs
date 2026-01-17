using ImplementRabbitMQ.API.DTOs;
using ImplementRabbitMQ.API.Models;

namespace ImplementRabbitMQ.API.Abstractions
{
    public interface IProductService
    {
        Task<bool> CreateProduct(ProductsDTO product);
        Task<bool> ProcessCreateProduct(ProductsDTO product);
    }
}
