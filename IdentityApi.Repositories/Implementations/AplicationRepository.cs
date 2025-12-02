using IdentityApi.Entities;
using IdentityApi.Persistence;
using IdentityApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IdentityApi.Repositories.Implementations
{
    public class AplicationRepository : RepositoryBase<Aplication>, IAplicationRepository
    {
        public AplicationRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
