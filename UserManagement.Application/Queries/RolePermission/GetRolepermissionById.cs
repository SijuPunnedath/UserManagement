using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs.RolePermission;

namespace UserManagement.Application.Queries.RolePermission
{
    public class GetRolepermissionById :IRequest<RolePermissionDto>
    {
        public int RolePermissionId { get; set; } = 0;
    }
   
}
