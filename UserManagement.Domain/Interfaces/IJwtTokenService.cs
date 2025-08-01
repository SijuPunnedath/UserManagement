using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs;

namespace UserManagement.Domain.Interfaces
{
    public interface IJwtTokenService
    {
        Task<LoginResponse> GenerateTokenAsync(UserManagement.Domain.Entities.User user);
        ClaimsPrincipal ValidateToken(string token);
    }
}
