using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs;
using UserManagement.Domain.Entities;

namespace UserManagement.Application.Interfaces
{
    public interface IJwtTokenService_1
    {
        Task<LoginResponse> GenerateTokenAsync(User user);
        ClaimsPrincipal ValidateToken(string token);
    }
}
