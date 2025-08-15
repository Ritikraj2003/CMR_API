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
        private readonly MongoDbContext _context;
        public ModuleRepository(MongoDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Module>> GetAllAsync() => await _context.Modules.Find(_ => true).ToListAsync();
        public async Task<Module> GetByIdAsync(string id) => await _context.Modules.Find(m => m.Id == id).FirstOrDefaultAsync();
        public async Task<Module> CreateAsync(Module module)
        {
            await _context.Modules.InsertOneAsync(module);
            return module;
        }
        public async Task UpdateAsync(string id, Module module) => await _context.Modules.ReplaceOneAsync(m => m.Id == id, module);
        public async Task DeleteAsync(string id) => await _context.Modules.DeleteOneAsync(m => m.Id == id);
    }
}
