using ITHelpdesk.API.Interfaces;
using ITHelpdesk.API.DTOs.Role;
using Microsoft.AspNetCore.Mvc;

namespace ITHelpdesk.API.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class RolesController : ControllerBase
    {
        private readonly IRoleService _service;
        public RolesController(IRoleService service) {

            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var roles = await _service.GetAllAsync();
            return Ok(roles);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            var role = await _service.GetByIdAsync(id);

            if (role == null)
            {
                return NotFound();
            }

            return Ok(role);
        }

        [HttpPost]
        public async Task<IActionResult> Create(RoleCreateDto dto )
        {
            if(string.IsNullOrWhiteSpace(dto.RoleName))
            {
                return BadRequest("Role Name is required");
            }
            var role = await _service.CreateAsync(dto.RoleName);
            return Ok(role);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, RoleUpdateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.RoleName))
            {
                return BadRequest("Role Name is required");
            }
            var updated = await _service.UpdateAsync(id, dto.RoleName);

            if (!updated)
            {
                return NotFound("Role not found.");
            }

            return Ok(
                new
                {
                    message = "Role updated successfully."
                });

        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await _service.DeleteAsync(id);
            if(!deleted)
            {
                return NotFound("Role not found.");
            }
            return Ok(
                new
                {
                    message = "Role deleted successfully."
                }
                );
        }
    }
}
