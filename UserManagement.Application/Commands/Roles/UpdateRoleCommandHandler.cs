using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs.Roles;

namespace UserManagement.Application.Commands.Roles
{
    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommand, RoleDto>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IKeycloakService _keycloakService;

        public UpdateRoleCommandHandler(IRoleRepository roleRepository, IKeycloakService keycloakService)
        {
            _roleRepository  = roleRepository;
            _keycloakService = keycloakService;
        }   

        public async Task<RoleDto> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
        {


            var role = await _roleRepository.GetByIdAsync(request.RoleId);

            if (role == null)
            {
                throw new ArgumentException("User not found");
            }

            // Update role in Keycloak
            //await _keycloakService.UpdateRoleAsync(role.KeycloakRoleId, request.Request);
            role.Name = request.Request.Name;
            role.Description = request.Request.Description;
            //role.UpdatedAt = DateTime.UtcNow;
            var updatedRole = await _roleRepository.UpdateAsync(role);
            return new RoleDto
            {
                Id = updatedRole.Id,
                Name = updatedRole.Name,
                Description = updatedRole.Description,
                //Permissions = updatedRole.RolePermissions.Select(rp => rp.Permission.Name).ToList()
            };

        }
    }
}
