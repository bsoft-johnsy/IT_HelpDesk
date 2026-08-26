using ITHelpdesk.API.Models;
using ITHelpdesk.API.Interfaces;
using ITHelpdesk.API.RepositoryInterfaces;
using System.Reflection.Metadata.Ecma335;

namespace ITHelpdesk.API.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repository;

        public RoleService(IRoleRepository repository) { 
            _repository = repository;
        }
        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            var roles = await _repository.GetAllAsync();

            return roles;
        }

        public async Task<Role?> GetByIdAsync(Guid roleId)
        {
            return await _repository.GetByIdAsync(roleId);
        }

        public async Task<Role?> CreateAsync(string roleName)
        {
            if(string.IsNullOrWhiteSpace(roleName))
            {
                throw new ArgumentException("Role Name is Required");
            }
            roleName = roleName.Trim();
            return await _repository.CreateAsync(roleName);
        }

        public async Task<bool> UpdateAsync(Guid roleId, string roleName)
        {
            if(roleId == Guid.Empty)
            {
                throw new ArgumentException("RoleID is rquired");
            }
            if (string.IsNullOrWhiteSpace(roleName))
            {
                throw new ArgumentException("Role Name is Required");
            }
            roleName = roleName.Trim();
            return await _repository.UpdateAsync(roleId, roleName);
        }

        public async Task<bool> DeleteAsync(Guid roleId)
        {
            if(roleId == Guid.Empty)
            {
                throw new ArgumentException("Role ID is required");
            }
            return await _repository.DeleteAsync(roleId);
        }
    }
}
