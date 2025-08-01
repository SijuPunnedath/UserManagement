using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Application.Commands.Permissions
{
    public class DeletePermissionCommand :IRequest<bool>
    {
        public int Id { get; set; }
    }
}
