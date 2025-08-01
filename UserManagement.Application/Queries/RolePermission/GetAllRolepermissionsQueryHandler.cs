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
    public class GetAllRolepermissionsQueryHandler : IRequestHandler<GetAllRolepermissionsQuery, List<RolePermissionDto>>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;

        public GetAllRolepermissionsQueryHandler(IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository ?? throw new ArgumentNullException(nameof(rolePermissionRepository));
        }

        public async Task<List<RolePermissionDto>> Handle(GetAllRolepermissionsQuery request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var rolePermissions = await _rolePermissionRepository.GetAllAsync();

            // Map domain entities to DTOs
            var rolePermissionDtos = rolePermissions.Select(rp => new RolePermissionDto
            {
                RolePermissionId = rp.RolePermissionId,
                RoleId = rp.RoleId,
                PermissionId = rp.PermissionId,
                CreatedAt = rp.CreatedAt
            }).ToList();

            return rolePermissionDtos;
        }
    }
  
}

