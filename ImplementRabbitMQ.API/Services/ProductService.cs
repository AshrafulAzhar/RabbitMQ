using ImplementRabbitMQ.API.Abstractions;
using ImplementRabbitMQ.API.DTOs;

namespace ImplementRabbitMQ.API.Services
{
    public class ProductService : IProductService
    {
        public readonly IProductRepository _productRepository;
        public readonly ILogger<ProductService> _logger;
        public readonly IRabbitMQProducer _rabbitMQProducer;
        public ProductService(IProductRepository productRepository, ILogger<ProductService> logger, IRabbitMQProducer rabbitMQProducer)
        {
            _productRepository = productRepository;
            _logger = logger;
            _rabbitMQProducer = rabbitMQProducer;
        }
        public Task<bool> CreateProduct(ProductsDTO productDto)
        {
            _rabbitMQProducer.SendProductMessage(productDto);
            _logger.LogInformation("Product message sent to RabbitMQ Producer");
            return Task.FromResult(true);

        }
        public Task<bool> ProcessCreateProduct(ProductsDTO productDto)
        {
            var product = new Models.Products
            {
                Name = productDto.Name,
                Amount = productDto.Amount
            };
            var ProductAdded = _productRepository.CreateProduct(product);
            return ProductAdded;

        }
    }
}
