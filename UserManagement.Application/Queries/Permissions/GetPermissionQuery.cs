using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;
using UserManagement.Shared.DTOs.Permission;

namespace UserManagement.Application.Queries.Permissions
{
    public class GetPermissionQuery :IRequest<PermissionDto>
    {
        public int Id { get; set; }
    }
}
