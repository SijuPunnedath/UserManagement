using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs.RolePermission;

namespace UserManagement.Application.Commands.RolePermission
{
    public class CreateRolePermissionCommandHandler : IRequestHandler<CreateRolePermissionCommand, RolePermissionDto>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;

        public CreateRolePermissionCommandHandler(IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository ?? throw new ArgumentNullException(nameof(rolePermissionRepository));
        }

        public async Task<RolePermissionDto> Handle(CreateRolePermissionCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            // Create role permission in local database
            var rolePermission = new Domain.Entities.RolePermission
            {
                RoleId = request.Rquest.RoleId,
                PermissionId = request.Rquest.PermissionId,
                CreatedAt = DateTime.UtcNow
            };
            var createdRolePermission = await _rolePermissionRepository.AddAsync(rolePermission);
            if (createdRolePermission == null)
            {
                throw new Exception("Failed to create role permission in local database");
            }
            return new RolePermissionDto
            {
                RolePermissionId = createdRolePermission.RolePermissionId,
                 RoleId = createdRolePermission.RoleId,
                PermissionId = createdRolePermission.PermissionId,
                CreatedAt = createdRolePermission.CreatedAt
            };


        }
    }

    //// Fix: Ensure CreateRolePermissionCommand implements IRequest<RolePermissionDto>
    //public class CreateRolePermissionCommand : IRequest<RolePermissionDto>
    //{
    //    // Add properties and logic as needed
    //}
}
