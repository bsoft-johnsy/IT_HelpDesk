using Dapper;
using ITHelpdesk.API.Data;
using ITHelpdesk.API.Models;
using ITHelpdesk.API.RepositoryInterfaces;
using System.Data;

namespace ITHelpdesk.API.Repositories;

public class RoleRepository : IRoleRepository
{

    private readonly DapperContext _context;

    public RoleRepository(DapperContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Role>> GetAllAsync()
    {
        using var connection = _context.CreateConnection();

        return await connection.QueryAsync<Role>(
            "master_role_getall",
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Role?> GetByIdAsync(Guid roleId)
    {
        using var connection = _context.CreateConnection();
        var parameters = new
        {
            RoleId = roleId
        };
            return await connection.QueryFirstOrDefaultAsync<Role>(
                "master_role_getbyid",
                parameters,
                commandType: CommandType.StoredProcedure
                );
    }

    public async Task<Role?> CreateAsync(string roleName)
    {
        using var connection = _context.CreateConnection();
        var parameters = new
        {
            RoleName = roleName
        };
        return await connection.QueryFirstOrDefaultAsync<Role>(
            "master_role_create",
            parameters,
            commandType: CommandType.StoredProcedure
            );
    }
    public async Task<bool> UpdateAsync(Guid roleId, string roleName)
    {
        using var connection = _context.CreateConnection();
        var parameters = new
        {
            RoleId = roleId,
            RoleName = roleName
        };
        return await connection.QuerySingleAsync<bool>(
            "master_role_update",
            parameters,
            commandType: CommandType.StoredProcedure
            );
    }

    public async Task<bool> DeleteAsync(Guid roleId)
    {
        using var connection = _context.CreateConnection();
        var parameters = new
        {
            RoleId = roleId
        };
        return await connection.QuerySingleAsync<bool>(
            "master_role_delete",
            parameters,
            commandType: CommandType.StoredProcedure
            );
    }
}
        
