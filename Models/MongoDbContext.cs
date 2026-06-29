using MongoDB.Driver;
using System.Security.Authentication;

namespace employee_testapicore.Models
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var settings = MongoClientSettings.FromConnectionString(
                configuration["MongoDbSettings:ConnectionString"]);

            // Force TLS 1.2
            settings.SslSettings = new SslSettings
            {
                EnabledSslProtocols = SslProtocols.Tls12
            };

            var client = new MongoClient(settings);

            _database = client.GetDatabase(
                configuration["MongoDbSettings:DatabaseName"]);
        }

        public IMongoCollection<Employee> Employees =>
            _database.GetCollection<Employee>("Employees");
    }
}