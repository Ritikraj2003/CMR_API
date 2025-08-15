using CMR_API.DBContext;
using CMR_API.Interfaces;
using CMR_API.Models;
using MongoDB.Driver;

namespace CMR_API.Repositories
{
    public class MasterLeadReposiotory:IMasterLead
    {
        private readonly MongoDbContext mongoDbContext;

        public MasterLeadReposiotory(MongoDbContext mongoDbContext)
        {
            this.mongoDbContext = mongoDbContext;
        }

        public async Task<IEnumerable<MasterLead>> AddBulkAsync(IEnumerable<MasterLead> leads)
        {
            await mongoDbContext.MasterLeads.InsertManyAsync(leads);
            return leads;
        }

        public async Task<IEnumerable<MasterLead>> GetAllAsync()
        {

            return await mongoDbContext.MasterLeads.Find(x => !x.IsDelted).ToListAsync();
        }
    }
}
