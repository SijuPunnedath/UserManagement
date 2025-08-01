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
    public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, List<RoleDto>?>
    {

        private readonly IRoleRepository _rolesRepository;

        public GetAllRolesQueryHandler(IRoleRepository rolesRepository)
        {
            _rolesRepository = rolesRepository; //?? throw new ArgumentNullException(nameof(rolesRepository)); 
        }

        public async Task<List<RoleDto>?> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
        {
            var roles   = await _rolesRepository.GetAllAsync();
           
            if (roles == null || !roles.Any())
            {
                return null; // or throw an exception if you prefer
            }

            return roles.Select(role => new RoleDto
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                isActive = role.isActive,
                //Permissions = role.RolePermissions.Select(rp => rp.Permission.Name).ToList()
            }).ToList();    
        }
    }
}
