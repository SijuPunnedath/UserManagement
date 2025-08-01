using MediatR;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs;

namespace UserManagement.Application.Commands
{
    public  class CreateUserCommand :IRequest<UserDto>
    {
        public CreateUserRequest Request { get; set; } = new();
       
    }
}
