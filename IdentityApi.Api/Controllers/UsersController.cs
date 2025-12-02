using IdentityApi.Dto.Request;
using IdentityApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace IdentityApi.Api.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService userService;

        public UsersController(IUserService userService)
        {
            this.userService = userService;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var response = await userService.RegisterAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await userService.LoginAsync(request);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpGet("GetUserByEmail/{email}")]
        public async Task<IActionResult> GetUserByEmail(string email)
        {
            var response = await userService.GetUserByEmail(email);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpGet("GetUsersByRole")]
        public async Task<IActionResult> GetUsersByRole([FromQuery] string? role = "")
        {
            var response = await userService.GetUsersByRole(role);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpPost("/{userId}/roles/grant")]
        public async Task<IActionResult> GrantRole(string userId, string roleName)
        {
            var response = await userService.GrantUserRole(userId, roleName);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpPost("/{email}/roles/grantByEmail")]
        public async Task<IActionResult> GrantRoleByEmail(string email, string roleName)
        {
            var response = await userService.GrantUserRoleByEmail(email, roleName);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpPost("/{userId}/roles/revoke")]
        public async Task<IActionResult> RevokeRoles(string userId)
        {
            var response = await userService.RevokeUserRoles(userId);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpGet("roles")]
        public async Task<IActionResult> GetRoles()
        {
            var response = await userService.GetRolesAsync();
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpPost("roles/create")]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            var response = await userService.CreateRoleAsync(roleName);
            return response.Success ? Ok(response) : BadRequest(response);
        }
        [HttpDelete("roles/remove/{roleName}")]
        public async Task<IActionResult> DeleteRole(string roleName)
        {
            var response = await userService.DeleteRoleAsync(roleName);
            return response.Success ? Ok(response) : BadRequest(response);
        }
    }
}
