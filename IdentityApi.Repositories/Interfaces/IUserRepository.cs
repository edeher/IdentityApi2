using IdentityApi.Entities;

namespace IdentityApi.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<CustomUser?> GetAsync(string id);
    }
}
