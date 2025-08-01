using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs.Roles;

namespace UserManagement.Application.Commands.Roles
{
    public class UpdateRoleCommand : IRequest<RoleDto>
    {
        public int RoleId { get; set; }
        public UpdateRoleRequest Request { get; set; } = new();
    }
}