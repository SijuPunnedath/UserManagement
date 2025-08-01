using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Commands.RolePermission
{
    public class DeleteRolepermissionCommand :IRequest<bool>
    {
        public int RolePermissionId { get; set; }
    }
}
