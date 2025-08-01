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
    

    public class CreatRoleCommandHandler : IRequestHandler<CreateRoleCommand, RoleDto>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IKeycloakService _keycloakService;

        public CreatRoleCommandHandler(IRoleRepository roleRepository, IKeycloakService keycloakService)
        {
            _roleRepository = roleRepository;
            _keycloakService = keycloakService;
        }
        public Task<RoleDto> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
        {
            

            // Create role in local database
            var role = new Domain.Entities.Role
            {
                Name = request.Request.Name,
                Description = request.Request.Description,
               
            };

            var createdRole = _roleRepository.AddAsync(role).Result;
            if (createdRole == null)
            {
                throw new Exception("Failed to create role in local database");
            }

            return Task.FromResult(new RoleDto
            {
                Id = createdRole.Id,
                Name = createdRole.Name,
                Description = createdRole.Description,
               // CreatedAt = createdRole.CreatedAt,
                //UpdatedAt = createdRole.UpdatedAt
            });
        }
    }
}
