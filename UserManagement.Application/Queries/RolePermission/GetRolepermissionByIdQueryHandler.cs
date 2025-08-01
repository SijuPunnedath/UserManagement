using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs.RolePermission;

namespace UserManagement.Application.Queries.RolePermission
{
    public class GetRolepermissionByIdQueryHandler :IRequestHandler<GetRolepermissionById, RolePermissionDto>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;

        public GetRolepermissionByIdQueryHandler(IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository ?? throw new ArgumentNullException(nameof(rolePermissionRepository));
        }

        public Task<RolePermissionDto> Handle(GetRolepermissionById request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }
            if (request.RolePermissionId <= 0)
            {
                throw new ArgumentException("RolePermissionId must be greater than zero.", nameof(request.RolePermissionId));
            }
            // Fetch role permission by ID from the repository
            return _rolePermissionRepository.GetByIdAsync(request.RolePermissionId)
                .ContinueWith(task =>
                {
                    var rolePermission = task.Result;
                    if (rolePermission == null)
                    {
                        throw new KeyNotFoundException($"Role permission with ID {request.RolePermissionId} not found.");
                    }
                    // Map domain entity to DTO
                    return new RolePermissionDto
                    {
                        RolePermissionId = rolePermission.RolePermissionId,
                        RoleId = rolePermission.RoleId,
                        PermissionId = rolePermission.PermissionId,
                        CreatedAt = rolePermission.CreatedAt
                        // UpdatedAt = rolePermission.UpdatedAt // Uncomment if you have an UpdatedAt property
                    };
                }, cancellationToken);
            
        }
    }   
    
}
