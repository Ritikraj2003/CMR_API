using CMR_API.Models;
using MongoDB.Driver;

namespace CMR_API.DBContext
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public IMongoCollection<User> Users { get; }
        public IMongoCollection<Role> Roles { get; }
        public IMongoCollection<Module> Modules { get; }
        public IMongoCollection<Feature> Features { get; }

        public IMongoCollection<MasterLead> MasterLeads {  get; }

        // Constructor to initialize MongoDbContext with connection string and database name  
        public MongoDbContext(string connectionString, string databaseName)
        {
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);

            Users = _database.GetCollection<User>("Users");
            Roles = _database.GetCollection<Role>("Roles");
            Modules = _database.GetCollection<Module>("Modules");
            Features = _database.GetCollection<Feature>("Features");
            MasterLeads = _database.GetCollection<MasterLead>("MasterLeads");
        }
    }
}
