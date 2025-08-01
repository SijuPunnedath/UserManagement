using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;

namespace UserManagement.Application.Commands.Permissions
{
    public class DeletePermissionCommandHandler :IRequestHandler<DeletePermissionCommand,bool>
    {
        private readonly IPermissionRepository _permisssionRepository;
        private readonly IKeycloakService _keycloakService;

        public DeletePermissionCommandHandler(IPermissionRepository permisssionRepository, IKeycloakService keycloakService)
        {
            _permisssionRepository = permisssionRepository;
            _keycloakService = keycloakService;
        }

        public async Task<bool> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission =await _permisssionRepository.GetByIdAsync(request.Id);
            if (permission == null) 
            {
                return false;
            }

            // Delete from Keycloak
            // await _keycloakService.DeleteUserAsync(user.KeycloakUserId);

            // Delete from local database
             await _permisssionRepository.Delete(request.Id);

            return true;

           
        }
    }
}
