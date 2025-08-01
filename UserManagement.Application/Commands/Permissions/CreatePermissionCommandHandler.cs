using FluentValidation.Results;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs.Permission;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Commands.Permissions
{


    public class CreatePermissionCommandHandler :IRequestHandler<CreatePermissionCommand,PermissionDto>
    {
        private readonly IPermissionRepository _permisssionRepository;
        private readonly IKeycloakService _keycloakService;

        public CreatePermissionCommandHandler(IPermissionRepository permisssionRepository, IKeycloakService keycloakService)
        {
            _permisssionRepository = permisssionRepository;
            _keycloakService = keycloakService;
        }

        public async Task<PermissionDto> Handle(CreatePermissionCommand request, CancellationToken cancellationToken)
        {
            //-- Create permission in Keycloak first

            var permission = new Permission
            {
                Name = request.request.Name,
                Description = request.request.Description
            };
          
            var createdPermission = await _permisssionRepository.AddAsync(permission);

            return new PermissionDto
            {
                Id = createdPermission.Id,
                Name = request.request.Name,
                Description = request.request.Description
            };

       
        }
    }
}
