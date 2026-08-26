using ITHelpdesk.API.Models;

namespace ITHelpdesk.API.Interfaces
{
    public interface IRoleService
    {
        Task<IEnumerable<Role>> GetAllAsync();
        Task<Role?> GetByIdAsync(Guid roleID);
        Task<Role?> CreateAsync(string roleName);
        Task<bool> UpdateAsync(Guid roleId, string roleName);
        Task<bool> DeleteAsync(Guid roleId);
    }
}
