using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs;

namespace UserManagement.Application.Commands
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IKeycloakService _keycloakService;

        public UpdateUserCommandHandler(IUserRepository userRepository, IKeycloakService keycloakService)
        {
            _userRepository = userRepository;
            _keycloakService = keycloakService;
        }

        public async Task<UserDto> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(command.UserId);
            if (user == null)
            {
                throw new ArgumentException("User not found");
            }

            // Update user in Keycloak
            await _keycloakService.UpdateUserAsync(user.KeycloakUserId,command.Request);

            // Update user in local database
            user.Email = command.Request.Email;
            user.FirstName = command.Request.FirstName;
            user.LastName = command .Request.LastName;
            user.IsActive = command.Request.IsActive;
            user.UpdatedAt = DateTime.UtcNow;

            var updatedUser = await _userRepository.UpdateAsync(user);

            return new UserDto
            {
                Id = updatedUser.Id,
                Username = updatedUser.Username,
                Email = updatedUser.Email,
                FirstName = updatedUser.FirstName,
                LastName = updatedUser.LastName,
                IsActive = updatedUser.IsActive,
                Roles = updatedUser.UserRoles.Select(ur => ur.Role.Name).ToList(),
                Permissions = updatedUser.UserPermissions.Select(up => up.Permission.Name)
                    .Concat(updatedUser.UserRoles.SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Name)))
                    .Distinct().ToList()
            };
        }
    }
}
