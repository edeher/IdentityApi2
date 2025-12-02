using IdentityApi.Entities;
using IdentityApi.Persistence;
using IdentityApi.Repositories.Interfaces;

namespace IdentityApi.Repositories.Implementations
{
    public class PersonRepository : RepositoryBase<Person>, IPersonRepository
    {
        public PersonRepository(ApplicationDbContext context) : base(context)
        {

        }
    }
}
