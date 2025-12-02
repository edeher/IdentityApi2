using IdentityApi.Entities;
using IdentityApi.Persistence;
using IdentityApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IdentityApi.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext context;

        public UserRepository(ApplicationDbContext context)
        {
            this.context = context;
        }
        public async Task<CustomUser?> GetAsync(string id)
        {
            return await context.Set<CustomUser>().Include(x => x.UserAplications).Where(x => x.Id == id).FirstOrDefaultAsync();
        }
    }
}
