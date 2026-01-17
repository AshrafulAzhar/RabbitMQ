using ImplementRabbitMQ.API.Abstractions;
using ImplementRabbitMQ.API.Models;
using ImplementRabbitMQ.API.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ImplementRabbitMQ.API.Repositories
{
    public class ProductRepository : IProductRepository
    {
        public readonly IMongoCollection<Products> _product;
        public readonly MongoDBSetting _setting;
        public ProductRepository(IMongoDatabase database, IOptions<MongoDBSetting> options)
        {
            _setting = options.Value;
            _product = database.GetCollection<Products>(_setting.ProductsCollection);
        }
        public async Task<bool> CreateProduct(Products product)
        {
            if (product == null)
            {
                return false;
            }
            try
            {
                await _product.InsertOneAsync(product);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
