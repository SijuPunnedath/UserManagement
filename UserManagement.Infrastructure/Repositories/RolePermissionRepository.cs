using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserManagement.Domain.Entities;
using UserManagement.Domain.Interfaces;
using UserManagement.Infrastructure.Data;

namespace UserManagement.Infrastructure.Repositories
{
    public class RolePermissionRepository : IRolePermissionRepository
    {
        private readonly UserManagementContext _context;
        public RolePermissionRepository(UserManagementContext context)
        {
         _context = context;
        }

        public async Task<RolePermission?> GetByIdAsync(int id)
        {
            return await _context.RolePermissions.FindAsync(id);
        }

        public async Task<List<RolePermission>> GetAllAsync()
        {
            return await _context.RolePermissions.ToListAsync();
        }

        public async Task<RolePermission> AddAsync(RolePermission rolePermission)
        {
            _context.RolePermissions.Add(rolePermission);
            await _context.SaveChangesAsync();
            return rolePermission;
        }

        public Task<bool> Delete(int id)
        {
            var rolePermission = _context.RolePermissions.Find(id);
            if (rolePermission == null)
            {
                return Task.FromResult(false);
            }
            _context.RolePermissions.Remove(rolePermission);
            return _context.SaveChangesAsync().ContinueWith(t => t.Result > 0);
        }
        

        public  Task<RolePermission> UpdatePermission(RolePermission rolePermission)
        {
            _context.RolePermissions.Update(rolePermission);
            return _context.SaveChangesAsync().ContinueWith(t => rolePermission);   
        }

        public async Task<List<RolePermission>> GetByRoleIdAsync(int roleId)
        {
           var rolePermissions = await  _context.RolePermissions
                .Where(rp => rp.RoleId == roleId)
                .ToListAsync();
            return rolePermissions; 
        }
    }
}
