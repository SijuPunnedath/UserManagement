using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserManagement.Shared.DTOs.Roles
{
    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int isActive { get; set; } = 1; // 1 for active, 0 for inactive   
        // Navigation properties
        public List<int> UserRoles { get; set; } = new();
        public List<int> RolePermissions { get; set; } = new();
    }
}
