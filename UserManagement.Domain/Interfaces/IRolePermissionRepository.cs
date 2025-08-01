using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;

namespace UserManagement.Domain.Interfaces
{
    public  interface IRolePermissionRepository
    {
        Task<RolePermission?> GetByIdAsync(int id);
        Task<List<RolePermission>> GetAllAsync();
        Task<RolePermission> AddAsync(RolePermission rolePermission);
        Task<bool> Delete(int id);
        Task<RolePermission> UpdatePermission(RolePermission rolePermission);
        Task<List<RolePermission>> GetByRoleIdAsync(int roleId);
       

    }
}
