using System.Collections.Generic;
using System.Threading.Tasks;
using CMR_API.Models;

namespace CMR_API.Interfaces
{
    public interface IModuleRepository
    {
        Task<IEnumerable<Module>> GetAllAsync();
        Task<Module> GetByIdAsync(string id);
        Task<Module> CreateAsync(Module module);
        Task UpdateAsync(string id, Module module);
        Task DeleteAsync(string id);
    }
}
