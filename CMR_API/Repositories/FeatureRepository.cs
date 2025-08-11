using CMR_API.Models;
using CMR_API.Interfaces;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMR_API.DBContext;
using System.Linq;

namespace CMR_API.Repositories
{
    public class FeatureRepository : IFeatureRepository
    {
        private readonly IMongoCollection<Feature> _features;
        public FeatureRepository(MongoDbContext context)
        {
            _features = context.Features;
        }
        public async Task<IEnumerable<Feature>> GetAllAsync() => await _features.Find(_ => true).ToListAsync();
        public async Task<Feature> GetByIdAsync(string id) => await _features.Find(f => f.Id == id).FirstOrDefaultAsync();
        public async Task<Feature> CreateAsync(Feature feature)
        {
            await _features.InsertOneAsync(feature);
            return feature;
        }
        public async Task UpdateAsync(string id, Feature feature) => await _features.ReplaceOneAsync(f => f.Id == id, feature);
        public async Task DeleteAsync(string id) => await _features.DeleteOneAsync(f => f.Id == id);
        public async Task<IEnumerable<Feature>> GetByModuleIdAsync(string moduleId) => await _features.Find(f => f.ModuleId == moduleId).ToListAsync();
    }
}
