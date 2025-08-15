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
        private readonly MongoDbContext _context;
        public FeatureRepository(MongoDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Feature>> GetAllAsync() => await _context.Features.Find(_ => true).ToListAsync();
        public async Task<Feature> GetByIdAsync(string id) => await _context.Features.Find(f => f.Id == id).FirstOrDefaultAsync();
        public async Task<Feature> CreateAsync(Feature feature)
        {
            await _context.Features.InsertOneAsync(feature);
            return feature;
        }
        public async Task UpdateAsync(string id, Feature feature) => await _context.Features.ReplaceOneAsync(f => f.Id == id, feature);
        public async Task DeleteAsync(string id) => await _context.Features.DeleteOneAsync(f => f.Id == id);
        public async Task<IEnumerable<Feature>> GetByModuleIdAsync(string moduleId) => await _context.Features.Find(f => f.ModuleId == moduleId).ToListAsync();
    }
}
