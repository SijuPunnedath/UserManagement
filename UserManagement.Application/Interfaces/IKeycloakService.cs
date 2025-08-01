using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Application.Commands;
using UserManagement.Shared.DTOs;

namespace UserManagement.Application.Interfaces
{
    
        public interface IKeycloakService_1
        {
            Task<string> CreateUserAsync(CreateUserRequest request);
            Task<bool> UpdateUserAsync(string keycloakUserId, UpdateUserCommand request);
            Task<bool> DeleteUserAsync(string keycloakUserId);
            Task<bool> ValidateUserCredentialsAsync(string username, string password);
        }

       
}
