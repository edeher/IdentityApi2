using IdentityApi.Entities;
using IdentityApi.Persistence;
using IdentityApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IdentityApi.Repositories.Implementations
{
    public class MenuRepository : RepositoryBase<Menu>, IMenuRepository
    {
        public MenuRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<ICollection<Menu>> GetByIdAplicationAsync(int idAplication)
        {
            return await context.Set<Menu>().Include(x => x.MenuRoles)
                .Where(x => x.IdAplication == idAplication)
                .ToListAsync();
        }
        public async Task<List<Menu>> GetMenusByApplicationAndRolesAsync(int applicationId, List<string> roleIds)
        {
            return await context.Set<Menu>()
                .Where(menu => menu.IdAplication == applicationId &&
                               menu.MenuRoles.Any(mr => roleIds.Contains(mr.IdRole)))
                .ToListAsync();
        }
    }
}
