using IdentityApi.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IdentityApi.Api.Controllers
{
    [ApiController]
    [Route("api/test")]
    public class TestController : ControllerBase
    {
        [HttpGet("1")]
        [AllowAnonymous] //Cualquiera sin autenticación
        public IActionResult GetFirst()
        {
            return Ok(new { value = "anonymous" });
        }

        [HttpGet("2")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "VISITANTE")] //Usuario con rol VISITANTE
        public IActionResult GetSecond()
        {
            var email = HttpContext.User.Claims.First(x => x.Type == ClaimTypes.Email).Value;
            return Ok(new { value = "visitante", email = email });
        }

        [HttpGet("3")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)] //Cualquier usuario autenticado
        public IActionResult GetThird()
        {
            var email = HttpContext.User.Claims.First(x => x.Type == ClaimTypes.Email).Value;
            return Ok(new { value = "sin rol", email = email });
        }

        [HttpGet("4")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = Constants.RoleAdmin)] //Usuario con rol ADMIN
        public IActionResult Getclaim()
        {
            var email = HttpContext.User.Identity.IsAuthenticated ? HttpContext.User.Claims.First(x => x.Type == ClaimTypes.Email).Value : "";
            return Ok(new { value = "admin", email = email });
        }
    }
}
