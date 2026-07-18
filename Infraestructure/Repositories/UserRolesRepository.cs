using Accounting.Domain;
using Accounting.Infraestructure.EF;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Infraestructure.Repositories
{
    public interface IUserRolesRepository : IRepository<UserRole>
    {
        Task<UserRole?> GetUserRoleByNameAsync(string roleName, CancellationToken cancellationToken);
    }
    public class UserRolesRepository : EFRepository<UserRole>, IUserRolesRepository
    {
        public UserRolesRepository(DbContext context) : base(context)
        {
        }
        public async Task<UserRole?> GetUserRoleByNameAsync(string roleName, CancellationToken cancellationToken)
        {
            return await _entities.AsNoTracking().FirstOrDefaultAsync(r => r.role == roleName, cancellationToken);
        }
    }
}
