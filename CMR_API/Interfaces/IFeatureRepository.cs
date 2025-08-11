using System.Collections.Generic;
using System.Threading.Tasks;
using CMR_API.Models;

namespace CMR_API.Interfaces
{
    public interface IFeatureRepository
    {
        Task<IEnumerable<Feature>> GetAllAsync();
        Task<Feature> GetByIdAsync(string id);
        Task<Feature> CreateAsync(Feature feature);
        Task UpdateAsync(string id, Feature feature);
        Task DeleteAsync(string id);
        Task<IEnumerable<Feature>> GetByModuleIdAsync(string moduleId);
    }
}
