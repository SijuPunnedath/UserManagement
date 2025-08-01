using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs.Permission;

namespace UserManagement.Application.Commands.Permissions
{
    public class CreatePermissionCommand :IRequest<PermissionDto>
    {
        public CreatePermissionDto request { get; set; } = new();
    }
}
