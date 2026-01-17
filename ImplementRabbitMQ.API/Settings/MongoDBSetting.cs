namespace ImplementRabbitMQ.API.Settings
{
    public class MongoDBSetting
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
        public string ProductsCollection { get; set; } = "Products";
    }
}
