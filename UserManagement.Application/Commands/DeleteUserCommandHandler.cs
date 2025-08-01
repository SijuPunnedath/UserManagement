using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;

namespace UserManagement.Application.Commands
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IKeycloakService _keycloakService;

        public DeleteUserCommandHandler(IUserRepository userRepository, IKeycloakService keycloakService)
        {
            _userRepository = userRepository;
            _keycloakService = keycloakService;
        }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.UserId);
            if (user == null)
            {
                return false;
            }

            // Delete from Keycloak
            await _keycloakService.DeleteUserAsync(user.KeycloakUserId);

            // Delete from local database
            await _userRepository.DeleteAsync(request.UserId);

            return true;
        }
    }
}
