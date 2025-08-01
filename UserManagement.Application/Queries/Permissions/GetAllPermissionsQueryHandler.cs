using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs.Permission;

namespace UserManagement.Application.Queries.Permissions
{
    public class GetAllPermissionsQueryHandler : IRequestHandler<GetAllPermissionsQuery,List<PermissionDto>>
    {
        private readonly IPermissionRepository _permissionRepository;

        public GetAllPermissionsQueryHandler(IPermissionRepository permissionRepository) 
        {
            _permissionRepository = permissionRepository;
        }

        public async Task<List<PermissionDto>> Handle(GetAllPermissionsQuery request, CancellationToken cancellationToken)
        {
            var permissions = await _permissionRepository.GetAllAsync();
            return permissions.Select(permission => new PermissionDto
            {
                Id = permission.Id,
                Name = permission.Name,
                Description = permission.Description
            }).ToList();

        }
    }
}
