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
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IKeycloakService _keycloakService;

        public LoginCommandHandler(
            IUserRepository userRepository,
            IJwtTokenService jwtTokenService,
            IKeycloakService keycloakService)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
            _keycloakService = keycloakService;
        }

        public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            // Validate credentials with Keycloak
            var isValid = await _keycloakService.ValidateUserCredentialsAsync(
                request.Request.Username,
                request.Request.Password);

            if (!isValid)
            {
                throw new UnauthorizedAccessException("Invalid credentials");
            }

            var user = await _userRepository.GetByUsernameAsync(request.Request.Username);
            if (user == null || !user.IsActive)
            {
                throw new UnauthorizedAccessException("User not found or inactive");
            }

            return await _jwtTokenService.GenerateTokenAsync(user);
        }

    }
}
