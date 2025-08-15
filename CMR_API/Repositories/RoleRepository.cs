using CMR_API.Models;
using CMR_API.Interfaces;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMR_API.DBContext;

namespace CMR_API.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly MongoDbContext _context;
        public RoleRepository(MongoDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Role>> GetAllAsync() => await _context.Roles.Find(_ => true).ToListAsync();
        public async Task<Role> GetByIdAsync(string id) => await _context.Roles.Find(r => r.Id == id).FirstOrDefaultAsync();
        public async Task<Role> CreateAsync(Role role)
        {
            await _context.Roles.InsertOneAsync(role);
            return role;
        }
        public async Task UpdateAsync(string id, Role role) => await _context.Roles.ReplaceOneAsync(r => r.Id == id, role);
        public async Task DeleteAsync(string id) => await _context.Roles.DeleteOneAsync(r => r.Id == id);
        public async Task AssignFeaturesAsync(string roleId, List<string> featureIds)
        {
            var update = Builders<Role>.Update.Set(r => r.FeatureIds, featureIds);
            await _context.Roles.UpdateOneAsync(r => r.Id == roleId, update);
        }
    }
}

