
namespace UserManagement.Shared.DTOs
{
    public class UpdateUserRequest
    {
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<int> RoleIds { get; set; } = new();
        public List<int> PermissionIds { get; set; } = new();
    }
}
