using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs.Permission;

namespace UserManagement.Application.Commands.Permissions
{
    public class UpdatePermissionCommand :IRequest<PermissionDto>
    {
        public int Id { get; set; }
        public UpdatePermissionDto request { get; set; } = new();
    }
}
