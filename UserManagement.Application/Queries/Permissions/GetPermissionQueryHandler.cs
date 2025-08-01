using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs.Permission;

namespace UserManagement.Application.Queries.Permissions
{
    public class GetPermissionQueryHandler : IRequestHandler<GetPermissionQuery, PermissionDto>
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly IKeycloakService _keycloakService;

        public GetPermissionQueryHandler(IPermissionRepository permissionRepository,IKeycloakService keycloakService)
        {
           _permissionRepository = permissionRepository;
            _keycloakService = keycloakService;
        }

        public async Task<PermissionDto> Handle(GetPermissionQuery request, CancellationToken cancellationToken)
        {
             var permission = await _permissionRepository.GetByIdAsync(request.Id);
            if (permission == null)
                return null;
           
            return new PermissionDto
            {
                Id = request.Id,
                Name = permission.Name,
                Description = permission.Description
            };
        }
    }
}
