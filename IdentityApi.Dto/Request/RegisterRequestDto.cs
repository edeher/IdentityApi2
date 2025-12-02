using System.ComponentModel.DataAnnotations;

namespace IdentityApi.Dto.Request
{
    public class RegisterRequestDto
    {
        [Required]
        [StringLength(200)]
        public string FirstName { get; set; } = default!;

        [Required]
        [StringLength(200)]
        public string LastName { get; set; } = default!;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress]
        public string Email { get; set; } = default!;

        [Required]
        public string Password { get; set; } = default!;

        [Compare(nameof(Password), ErrorMessage = "Las contraseñas deben ser iguales")]
        public string ConfirmPassword { get; set; } = default!;
    }
}
