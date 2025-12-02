using IdentityApi.Dto.Request;
using IdentityApi.Dto.Response;

namespace IdentityApi.Services.Interface
{
    public interface IMenuService
    {
        Task<BaseResponseGeneric<int>> AddAsync(MenuRequestDto request);
        Task<BaseResponseGeneric<ICollection<MenuResponseDto>>> GetByAplicationAsync(int idAplication, string email);
    }
}
