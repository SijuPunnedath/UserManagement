using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs.RolePermission;

namespace UserManagement.Application.Commands.RolePermission
{
    public class CreateRolePermissionCommand : IRequest<RolePermissionDto>
    {
        public required CreateRolePermissionDto Rquest { get; set; }
    }
}
