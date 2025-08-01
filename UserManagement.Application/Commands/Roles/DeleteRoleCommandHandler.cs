using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;

namespace UserManagement.Application.Commands.Roles
{
    public class DeleteRoleCommandHandler : IRequestHandler<DeleteRoleCommand, bool>
    {
        private readonly IRoleRepository _roleRepository;
        private readonly IKeycloakService _keycloakService;

        public DeleteRoleCommandHandler(IRoleRepository roleRepository, IKeycloakService keycloakService)
        {
             _roleRepository = roleRepository;
            _keycloakService = keycloakService;
        }
        public async Task<bool> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            var role = _roleRepository.GetByIdAsync(request.RoleId);
            if (role == null)
            {
                throw new ArgumentException("User not found");
            }

            // Delete from Keycloak
           // await _keycloakService.DeleteUserAsync(user.KeycloakUserId);

            //-- Delete from local database
            await _roleRepository.DeleteAsync(request.RoleId);

            return true;
        }
    }
}
