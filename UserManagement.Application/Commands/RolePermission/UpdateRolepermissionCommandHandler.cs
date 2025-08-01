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
    public class UpdateRolepermissionCommandHandler : IRequestHandler<UpdateRolepermissionCommand, RolePermissionDto>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;

        public UpdateRolepermissionCommandHandler(IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository;
        }

        public async Task<RolePermissionDto> Handle(UpdateRolepermissionCommand request, CancellationToken cancellationToken)
        {
            var rolePermission = await _rolePermissionRepository.GetByIdAsync(request.RolePermission.RolePermissionId);
            if (rolePermission == null)
            {
                throw new ArgumentException("Role Permission not found");
            }

            // Update role permission in local database
            rolePermission.RolePermissionId = request.RolePermission.RolePermissionId; // Fixed property assignment
            rolePermission.PermissionId = request.RolePermission.PermissionId; // Corrected property access
            //rolePermission. = DateTime.UtcNow;

            var updatedRolePermission = await _rolePermissionRepository.UpdatePermission(rolePermission);

            return new RolePermissionDto
            {
                RolePermissionId = updatedRolePermission.RolePermissionId,
                RoleId = updatedRolePermission.RoleId,
                PermissionId = updatedRolePermission.PermissionId,
                CreatedAt = updatedRolePermission.CreatedAt,
                //UpdatedAt = updatedRolePermission.UpdatedAt
            };
        }
    }
}
