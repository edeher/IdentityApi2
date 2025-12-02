using IdentityApi.Dto.Request;
using IdentityApi.Dto.Response;

namespace IdentityApi.Services.Interface
{
    public interface IUserService
    {
        Task<BaseResponseGeneric<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request);
        Task<BaseResponseGeneric<LoginResponseDto>> LoginAsync(LoginRequestDto request);
        //--------------------------------------------------------------------------------------
        Task<BaseResponseGeneric<List<UserResponseDto>>> GetUsersByRole(string? role);
        Task<BaseResponseGeneric<UserResponseDto>> GetUserByEmail(string email);
        Task<BaseResponse> CreateRoleAsync(string roleName);
        Task<BaseResponse> DeleteRoleAsync(string roleName);
        Task<BaseResponseGeneric<List<RoleResponseDto>>> GetRolesAsync();
        Task<BaseResponse> GrantUserRole(string userId, string roleName);
        Task<BaseResponse> GrantUserRoleByEmail(string email, string roleName);
        Task<BaseResponse> RevokeUserRoles(string userId);
    }
}
