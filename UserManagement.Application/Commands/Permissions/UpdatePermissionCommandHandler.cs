using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs.Permission;

namespace UserManagement.Application.Commands.Permissions
{
    public class UpdatePermissionCommandHandler :IRequestHandler<UpdatePermissionCommand, PermissionDto>
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IKeycloakService _keycloakService;

        public UpdatePermissionCommandHandler(IPermissionRepository permissionRepository, IKeycloakService keycloakService)
        {
            _permissionRepository = permissionRepository ?? throw new ArgumentNullException(nameof(permissionRepository));
            _keycloakService = keycloakService;
        }

        public  async Task<PermissionDto> Handle(UpdatePermissionCommand request, CancellationToken cancellationToken)
        {

            var permission = await _permissionRepository.GetByIdAsync(request.Id);
            if (permission == null)
            {
                throw new ArgumentException("Permission found");

            }

            // Update permission in Keycloak

            permission.Name = request.request.Name;
            permission.Description = request.request.Description;   
            
          await  _permissionRepository.UpdatePermission(permission);

            return new PermissionDto
            {
                Name = permission.Name,
                Description = permission.Description,
            };
            
        }
    }
}
