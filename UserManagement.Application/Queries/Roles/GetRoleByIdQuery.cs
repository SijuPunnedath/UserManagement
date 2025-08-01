using MediatR;
using UserManagement.Shared.DTOs;
using UserManagement.Shared.DTOs.Roles;

namespace UserManagement.Application.Queries.Roles
{
    public class GetRoleByIdQuery :IRequest<RoleDto?>
    {
        public int RoleId { get; set; }
    }
}

