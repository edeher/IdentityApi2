using IdentityApi.Entities;

namespace IdentityApi.Dto.Response
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = default!;
        public DateTime ExpirationDate { get; set; }
        public List<string> Roles { get; set; } = default!;
        public PersonResponseDto Person { get; set; }
        public SedeResponseDto Sede { get; set; }
        public List<AplicationResponseDto> Aplications { get; set; }

    }
}
