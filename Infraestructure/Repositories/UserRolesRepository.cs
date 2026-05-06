using Accounting.Domain;
using Accounting.Infraestructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{
    public interface IUserRolesRepository
    {
    }
    public class UserRolesRepository : EFRepository<UserRole>, IUserRolesRepository
    {
        public UserRolesRepository(DbContext context) : base(context)
        {
        }
        public async Task<UserRole?> GetUserRoleByNameAsync(string roleName)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(r => r.role == roleName);
        }
    }
}
