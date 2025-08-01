using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs;

namespace UserManagement.Application.Commands
{
    public class UpdateUserCommand : IRequest<UserDto>
    {
        public int UserId { get; set; }
        public UpdateUserRequest Request { get; set; } = new();
    }
}
