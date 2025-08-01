using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Commands;
using UserManagement.Application.Commands.Roles;
using UserManagement.Application.Queries.Roles;
using UserManagement.Shared.DTOs.Roles;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("GetAllRoles")]
        [Authorize]
        public async Task<ActionResult<List<RoleDto>>> GetAllRoles()
        {
            var roles = await _mediator.Send(new GetAllRolesQuery());
            return Ok(roles);
        }

        [HttpGet("GetRole")]
        [Authorize]
        public async Task<ActionResult<RoleDto>> GetRoleById(int id)
        {
            var role = await _mediator.Send(new GetRoleByIdQuery { RoleId = id });
            if (role == null)
            {
                return NotFound();
            }
            return Ok(role);
        }

        [HttpPost("CreateRole")]
        [Authorize]
        public async Task<ActionResult<RoleDto>> CreateRole(CreateRoleDto request)
        {
            var role = await _mediator.Send(new CreateRoleCommand { Request= request});
            return CreatedAtAction(nameof(GetRoleById), new { id =role.Id }, role);
        }


        [HttpPost("DeleteRole")]
        [Authorize]
        public async Task<ActionResult<bool>> DeleteRole(int id)
        {
            var result = await _mediator.Send(new DeleteRoleCommand { RoleId = id });
            if (!result)
                return NotFound();

            return NoContent();
        }

    }
}
