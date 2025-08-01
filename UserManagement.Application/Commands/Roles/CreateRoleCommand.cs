using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;
using UserManagement.Shared.DTOs.Roles;
namespace UserManagement.Application.Commands.Roles
{
    public class CreateRoleCommand :IRequest<RoleDto>
    {
        public CreateRoleDto Request { get; set; } = new();
    }
}
