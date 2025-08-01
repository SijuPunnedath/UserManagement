using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Application.Commands.RolePermission;
using UserManagement.Application.Queries.RolePermission;
using UserManagement.Shared.DTOs.RolePermission;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RolePermissionController(IMediator mediator)
        {
           _mediator = mediator; 
        }

        [HttpGet]
        public IActionResult GetAllRolePermissions()
        {
          var RolePermissions = _mediator.Send(new GetAllRolepermissionsQuery());
            // This method should call the GetAllRolepermissionsQueryHandler to get all role permissions
            // For now, returning a placeholder response
            return Ok( RolePermissions);

        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetRolePermissionById(int id)
        {
            var rolePermission = _mediator.Send(new GetRolepermissionById { RolePermissionId = id });
            // This method should call the GetRolepermissionByIdQueryHandler to get a role permission by ID
            if (rolePermission == null)
            {
                return NotFound(new { Message = $"Role permission with ID {id} not found" });
            }
            return Ok(rolePermission);
        }

        [HttpPost]
        public IActionResult CreateRolePermission([FromBody] CreateRolePermissionDto rolePermissionDto)
        {
            var createdRolePermission = _mediator.Send(new CreateRolePermissionCommand { Rquest = rolePermissionDto });
            // This method should call the CreateRolePermissionCommandHandler to create a new role permission
            return CreatedAtAction(nameof(GetRolePermissionById), new { id = createdRolePermission.Result.RolePermissionId }, createdRolePermission.Result);
        }

        [HttpPost]
        [Route("Update")]
        public async Task<IActionResult> UpdateRolePermission([FromBody] RolePermissionDto rolePermission)
        {
            var updatedRolePermission = await _mediator.Send(new UpdateRolepermissionCommand
            {
                RolePermission = rolePermission
            });

            // Ensure the result is cast to the correct type
            if (updatedRolePermission != null)
            {
                return Ok(updatedRolePermission);
            }

            return BadRequest(new { Message = "Failed to update role permission" });
        }
        
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteRolePermission(int id)
        {
            var result = _mediator.Send(new DeleteRolepermissionCommand { RolePermissionId = id });
            if (!result.Result)
            {
                return NotFound(new { Message = $"Role permission with ID {id} not found" });
            }

            // This method should call the DeleteRolepermissionCommandHandler to delete a role permission by ID

            return Ok(new { Message = $"Role permission with ID {id} deleted successfully" });
        }
       
        [HttpGet]
        [Route("GetRolePermissionsByRoleId/{roleId:int}")]
        public IActionResult GetRolePermissionsByRoleId(int roleId)
        {
            // This method should call the GetRolePermissionsByRoleIdQueryHandler to get role permissions by role ID
            // For now, returning a placeholder response
            return Ok(new { Message = $"Get role permissions by Role ID: {roleId}" });
        }
    }
}