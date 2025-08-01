using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs;

namespace UserManagement.Domain.Interfaces
{
    public interface IKeycloakService
    {
        Task<string> CreateUserAsync(CreateUserRequest request);
        Task<bool> UpdateUserAsync(string keycloakUserId, UpdateUserRequest request);
        Task<bool> DeleteUserAsync(string keycloakUserId);
        Task<bool> ValidateUserCredentialsAsync(string username, string password);
    }
}
