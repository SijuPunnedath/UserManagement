using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs.Roles;

namespace UserManagement.Application.Queries.Roles
{
    public class GetRoleByIdQueryHandler : IRequestHandler<GetRoleByIdQuery, RoleDto?>
    {
       
        private readonly IRoleRepository _roleRepository;

        public GetRoleByIdQueryHandler(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }  
        
        public async Task<RoleDto?> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
        {

            var role = await _roleRepository.GetByIdAsync(request.RoleId);
            if (role == null) return null;
            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
               // Permissions = role.RolePermissions.Select(rp => rp.Permission.Name).ToList()
            };  

        }
    }
}
