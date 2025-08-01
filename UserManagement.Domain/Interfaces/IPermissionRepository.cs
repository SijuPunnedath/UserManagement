using UserManagement.Domain.Entities;
namespace UserManagement.Domain.Interfaces
{
    public interface IPermissionRepository
    {
        Task<Permission?> GetByIdAsync(int id);
        Task<List<Permission>> GetAllAsync();
        Task<Permission> AddAsync(Permission permission);
        Task<bool> Delete(int id);
        Task<Permission> UpdatePermission(Permission permission);
    }
}
