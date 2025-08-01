using MediatR;
using UserManagement.Domain.Interfaces;
using UserManagement.Domain.Entities;
using UserManagement.Shared.DTOs;

namespace UserManagement.Application.Commands
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
    {

        private readonly IUserRepository _userRepository;
        private readonly IKeycloakService _keycloakService;

        public CreateUserCommandHandler(IUserRepository userRepository, IKeycloakService keycloakService)
        {
            _userRepository = userRepository;
            _keycloakService = keycloakService;
        }

        public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            // Create user in Keycloak first
            var keycloakUserId = await _keycloakService.CreateUserAsync(request.Request);

            // Create user in local database
            var user = new User
            {
                Username = request.Request.Username,
                Email = request.Request.Email,
                FirstName = request.Request.FirstName,
                LastName = request.Request.LastName,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Request.Password),
                KeycloakUserId = keycloakUserId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _userRepository.AddAsync(user);

            return new UserDto
            {
                Id = createdUser.Id,
                Username = createdUser.Username,
                Email = createdUser.Email,
                FirstName = createdUser.FirstName,
                LastName = createdUser.LastName,
                IsActive = createdUser.IsActive
            };
        }
    }
}
