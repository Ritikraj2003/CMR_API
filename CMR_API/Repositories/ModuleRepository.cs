using CMR_API.Models;
using CMR_API.Interfaces;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Threading.Tasks;
using CMR_API.DBContext;

namespace CMR_API.Repositories
{
    public class ModuleRepository : IModuleRepository
    {
        private readonly IMongoCollection<Module> _modules;
        public ModuleRepository(MongoDbContext context)
        {
            _modules = context.Modules;
        }
        public async Task<IEnumerable<Module>> GetAllAsync() => await _modules.Find(_ => true).ToListAsync();
        public async Task<Module> GetByIdAsync(string id) => await _modules.Find(m => m.Id == id).FirstOrDefaultAsync();
        public async Task<Module> CreateAsync(Module module)
        {
            await _modules.InsertOneAsync(module);
            return module;
        }
        public async Task UpdateAsync(string id, Module module) => await _modules.ReplaceOneAsync(m => m.Id == id, module);
        public async Task DeleteAsync(string id) => await _modules.DeleteOneAsync(m => m.Id == id);
    }
}
