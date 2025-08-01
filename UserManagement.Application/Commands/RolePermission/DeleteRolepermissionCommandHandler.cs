using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;

namespace UserManagement.Application.Commands.RolePermission
{
    public class DeleteRolepermissionCommandHandler :IRequestHandler<DeleteRolepermissionCommand, bool>
    {
        private readonly IRolePermissionRepository _rolePermissionRepository;

        public DeleteRolepermissionCommandHandler(IRolePermissionRepository rolePermissionRepository)
        {
            _rolePermissionRepository = rolePermissionRepository;
        }

        public async Task<bool> Handle(DeleteRolepermissionCommand request, CancellationToken cancellationToken)
        {
            if (request.RolePermissionId <= 0)
            {
                throw new ArgumentException("Invalid Role Permission ID");
            }
            var result = await _rolePermissionRepository.Delete(request.RolePermissionId);
            return result;
        }   
    }
}
