using APIService.Entities;

namespace APIService.Repository.Interface
{
    public interface IMasterResidenceRepository
    {
        Task<List<MasterResidence>> GetAllAsync();
        Task<MasterResidence?> GetByIdAsync(string id);
        Task<MasterResidence> CreateAsync(MasterResidence residence);
        Task<bool> UpdateAsync(MasterResidence residence);
        Task<bool> DeleteAsync(string id);
    }
}
