using System.Collections.Generic;
using System.Threading.Tasks;
using CMR_API.Models;

namespace CMR_API.Interfaces
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role> GetByIdAsync(string id);
        Task<Role> CreateAsync(Role role);
        Task UpdateAsync(string id, Role role);
        Task DeleteAsync(string id);
        // Optionally, add methods for assigning features to a role
        Task AssignFeaturesAsync(string roleId, List<string> featureIds);
    }
}

