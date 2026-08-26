using ITHelpdesk.API.Models;

namespace ITHelpdesk.API.RepositoryInterfaces
{
    public interface IRoleRepository
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role?> GetByIdAsync(Guid roleId);
        Task<Role?> CreateAsync(string roleName);
        Task<bool> UpdateAsync(Guid roleId, string roleName);
        Task<bool> DeleteAsync(Guid roleId);
    }
}
