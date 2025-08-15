using CMR_API.Models;

namespace CMR_API.Interfaces
{
    public interface IMasterLead
    {
        Task<IEnumerable<MasterLead>> GetAllAsync();
        Task<IEnumerable<MasterLead>> AddBulkAsync(IEnumerable<MasterLead> leads);
    }
}
