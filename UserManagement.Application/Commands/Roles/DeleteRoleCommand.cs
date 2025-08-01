using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Commands.Roles
{
    public class DeleteRoleCommand : IRequest<bool>
    {
        public int RoleId { get; set; }
    }
}
