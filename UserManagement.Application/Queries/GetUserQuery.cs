using MediatR;
using UserManagement.Domain.Interfaces;
using UserManagement.Shared.DTOs;

namespace UserManagement.Application.Queries
{
   
    public class GetUserQuery:IRequest<UserDto?>
    {
        public int UserId { get; set; }
    }
}
