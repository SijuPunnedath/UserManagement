using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs.Roles;

namespace UserManagement.Application.Queries.Roles
{
    public class GetAllRolesQuery:IRequest<List<RoleDto>>
    {

    }
}
