using IdentityApi.Entities;
using IdentityApi.Persistence;
using IdentityApi.Repositories.Interfaces;

namespace IdentityApi.Repositories.Implementations
{
    public class SedeRepository : RepositoryBase<Sede>, ISedeRepository
    {
        public SedeRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
