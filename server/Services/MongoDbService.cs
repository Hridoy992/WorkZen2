using Microsoft.Extensions.Options;
using MongoDB.Driver;
using WorkZenApi.Models;

namespace WorkZenApi.Services
{
    public class MongoDbSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
    }

    public class MongoDbService
    {
        private readonly IMongoDatabase _db;
        public MongoDbService(IOptions<MongoDbSettings> options)
        {
            var client = new MongoClient(options.Value.ConnectionString);
            _db = client.GetDatabase(options.Value.DatabaseName);
        }

        public IMongoCollection<User> Users => _db.GetCollection<User>("users");
        public IMongoCollection<Department> Departments => _db.GetCollection<Department>("departments");
        public IMongoCollection<Employee> Employees => _db.GetCollection<Employee>("employees");
        public IMongoCollection<Leave> Leaves => _db.GetCollection<Leave>("leaves");
        public IMongoCollection<Attendance> Attendance => _db.GetCollection<Attendance>("attendance");
        public IMongoCollection<Salary> Salaries => _db.GetCollection<Salary>("salaries");
    }
}
