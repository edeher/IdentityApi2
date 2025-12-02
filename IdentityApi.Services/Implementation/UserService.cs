using IdentityApi.Dto.Request;
using IdentityApi.Dto.Response;
using IdentityApi.Entities;
using IdentityApi.Persistence;
using IdentityApi.Repositories.Implementations;
using IdentityApi.Repositories.Interfaces;
using IdentityApi.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Constants = IdentityApi.Persistence.Constants;

namespace IdentityApi.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly UserManager<CustomUser> userManager;
        private readonly IConfiguration configuration;
        private readonly SignInManager<CustomUser> signInManager;
        private readonly ILogger<UserService> logger;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ApplicationDbContext context;
        private readonly IPersonRepository personRepository;
        private readonly ISedeRepository sedeRepository;
        private readonly IAplicationRepository aplicationRepository;
        private readonly IUserRepository userRepository;

        public UserService(
            UserManager<CustomUser> userManager, 
            IConfiguration configuration,
            SignInManager<CustomUser> signInManager, 
            ILogger<UserService> logger,
            RoleManager<IdentityRole> roleManager, 
            ApplicationDbContext context,
            IPersonRepository personRepository,
            ISedeRepository sedeRepository,
            IAplicationRepository aplicationRepository,
            IUserRepository userRepository
            )
        {
            this.userManager = userManager;
            this.configuration = configuration;
            this.signInManager = signInManager;
            this.logger = logger;
            this.roleManager = roleManager;
            this.context = context;
            this.personRepository = personRepository;
            this.sedeRepository = sedeRepository;
            this.aplicationRepository = aplicationRepository;
            this.userRepository = userRepository;
        }
        public async Task<BaseResponseGeneric<RegisterResponseDto>> RegisterAsync(RegisterRequestDto request)
        {
            var response = new BaseResponseGeneric<RegisterResponseDto>();
            try
            {
                var user = new CustomUser
                {
                    UserName = request.Email,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    EmailConfirmed = true
                };
                var resultado = await userManager.CreateAsync(user, request.ConfirmPassword);
                if (resultado.Succeeded)
                {
                    user = await userManager.FindByEmailAsync(request.Email);

                    if (user is not null)
                    {
                        //Añado a todo usuario nuevo a un rol por defecto, en este caso Customer
                        await userManager.AddToRoleAsync(user, Constants.RoleCustomer);
                        response.Success = true;

                        var tokenResponse = await ConstruirToken(user);//returning jwt
                        response.Data = new RegisterResponseDto
                        {
                            UserId = user.Id,
                            Token = tokenResponse.Token,
                            ExpirationDate = tokenResponse.ExpirationDate,
                            Roles = tokenResponse.Roles,
                        };
                    }
                }
                else
                {
                    response.Success = false;
                    response.ErrorMessage = string.Join(" ", resultado.Errors.Select(x => x.Description).ToArray());
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al registrar el usuario.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponseGeneric<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            var response = new BaseResponseGeneric<LoginResponseDto>();
            try
            {
                var resultado = await signInManager.PasswordSignInAsync(request.Username, request.Password, isPersistent: false, lockoutOnFailure: false);
                if (resultado.Succeeded)
                {
                    var user = await userManager.FindByEmailAsync(request.Username);
                    response.Success = true;
                    response.Data = await ConstruirToken(user);
                }
                else
                {
                    response.ErrorMessage = "Credenciales incorrectas.";
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        private async Task<LoginResponseDto> ConstruirToken(CustomUser user)
        {
            var claims = new List<Claim>()
               {
                   new Claim(ClaimTypes.Email,user.Email ?? string.Empty), //Nunca enviar data sensible en un claim
                   new Claim(ClaimTypes.Name,$"{user.FirstName} {user.LastName}")
               };

            var roles = await userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            //Persona
            var persona = await personRepository.GetAsync(user.IdPerson);

            var personaDto = new PersonResponseDto
            {
                Id = persona.Id,
                Name = persona.Name
            };

            //Sede
            var sede = await sedeRepository.GetAsync(user.IdSede);
            var sedeDto = new SedeResponseDto
            {
                Id = sede.Id,
                Description = sede.Description
            };

            //Aplicaciones
            List<int> idAplications = new List<int>();
            var aplicationsDto = new List<AplicationResponseDto>();

            var customUser = await userRepository.GetAsync(user.Id);

            user.UserAplications = customUser != null ? customUser.UserAplications.ToList() : new List<UserAplication>();

            if (user.Id != null)
            {
                foreach (var item in user.UserAplications)
                {
                    idAplications.Add(item.IdAplication);
                }
                var aplications = await aplicationRepository.GetAsync(x => idAplications.Contains(x.Id));

                aplicationsDto = aplications.Select(x => new AplicationResponseDto
                {
                    Id = x.Id,
                    Description = x.Description,
                }).ToList();
            }

            //JWT Signing
            var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:JWTKey"].ToString()));
            var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);
            var expiracion = DateTime.UtcNow.AddSeconds(Convert.ToDouble(configuration["JWT:LifetimeInSeconds"].ToString()));

            var securityToken = new JwtSecurityToken(issuer: null, audience: null, claims: claims, signingCredentials: credenciales, expires: expiracion);
            return new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(securityToken),
                ExpirationDate = expiracion,
                Roles = roles.ToList(),
                Person = personaDto,
                Sede = sedeDto,
                Aplications = aplicationsDto
            };
        }
        public async Task<BaseResponseGeneric<List<UserResponseDto>>> GetUsersByRole(string? role)
        {
            var response = new BaseResponseGeneric<List<UserResponseDto>>();
            try
            {
                List<CustomUser> resultado = new();
                if (role.Length > 0)
                {
                    resultado = (await userManager.GetUsersInRoleAsync(role)).ToList();
                }
                else
                {
                    resultado = await context.Users.ToListAsync();
                }
                //var resultado = usersInRole.ToList();                

                var listResponse = new List<UserResponseDto>();
                foreach (var user in resultado)
                {
                    var roles = await userManager.GetRolesAsync(user);
                    listResponse.Add(new UserResponseDto
                    {
                        Id = user.Id,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Email = user.Email ?? string.Empty,
                        Roles = roles.ToList()
                    });
                }

                if (resultado.Count > 0)
                {
                    response.Success = true;
                    response.Data = listResponse;
                }
                else
                {
                    response.ErrorMessage = "Ningun usuario encontrado.";
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponseGeneric<UserResponseDto>> GetUserByEmail(string email)
        {
            var response = new BaseResponseGeneric<UserResponseDto>();
            try
            {
                var person = await userManager.Users.Where(x => x.Email == email).FirstOrDefaultAsync();// .FirstOrDefaultAsync(u => u.Email == email);

                if (person is not null)
                {
                    var roles = await userManager.GetRolesAsync(person);
                    var personDto = new UserResponseDto
                    {
                        Id = person.Id,
                        Email = person.Email ?? string.Empty,
                        FirstName = person.FirstName,
                        LastName = person.LastName,
                        Roles = roles.ToList()
                    };

                    response.Success = true;
                    response.Data = personDto;
                }
                else
                {
                    response.ErrorMessage = "Ningun usuario encontrado.";
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponse> CreateRoleAsync(string roleName)
        {
            var response = new BaseResponse();
            try
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    response.ErrorMessage = "El rol ya existe.";
                    return response;
                }

                var resultado = await roleManager.CreateAsync(new IdentityRole(roleName.ToUpper()));

                if (resultado.Succeeded)
                {
                    response.Success = true;
                }
                else
                {
                    response.ErrorMessage = string.Join(" ", resultado.Errors.Select(x => x.Description).ToArray());
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al registrar el usuario.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponse> DeleteRoleAsync(string roleName)
        {
            var response = new BaseResponse();
            try
            {
                var role = await roleManager.FindByNameAsync(roleName);
                if (role is null)
                {
                    response.ErrorMessage = "Rol no encontrado.";
                    return response;
                }

                var resultado = await roleManager.DeleteAsync(role);

                if (resultado.Succeeded)
                {
                    response.Success = true;
                }
                else
                {
                    response.ErrorMessage = string.Join(" ", resultado.Errors.Select(x => x.Description).ToArray());
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al registrar el usuario.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponseGeneric<List<RoleResponseDto>>> GetRolesAsync()
        {
            var response = new BaseResponseGeneric<List<RoleResponseDto>>();
            try
            {
                var rolesData = await roleManager.Roles.Select(x => new RoleResponseDto
                {
                    Id = x.Id,
                    Name = x.Name ?? string.Empty,
                    NormalizedName = x.NormalizedName ?? string.Empty
                }).ToListAsync();

                if (rolesData is not null)
                {
                    response.Success = true;
                    response.Data = rolesData;
                }
                else
                {
                    response.ErrorMessage = "Ningun rol encontrado.";
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponse> GrantUserRole(string userId, string roleName)
        {
            var response = new BaseResponse();
            try
            {
                //Validar si existe el usuario
                var user = await userManager.FindByIdAsync(userId);
                if (user is null)
                {
                    response.ErrorMessage = "Usuario no encontrado";
                    return response;
                }

                //Validar si existe el rol

                var roleExists = await roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    response.ErrorMessage = "Rol no encontrado";
                    return response;
                }

                // Verificar si el usuario ya tiene el rol
                if (await userManager.IsInRoleAsync(user, roleName))
                {
                    response.ErrorMessage = "El usuario ya tiene asignado este rol";
                    return response;
                }

                var resultado = await userManager.AddToRoleAsync(user, roleName);

                if (resultado.Succeeded)
                {
                    response.Success = true;
                }
                else
                {
                    response.ErrorMessage = string.Join(" ", resultado.Errors.Select(x => x.Description).ToArray());
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al registrar el usuario.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponse> GrantUserRoleByEmail(string email, string roleName)
        {
            var response = new BaseResponse();
            try
            {
                //Validar si existe el usuario
                var user = await userManager.FindByEmailAsync(email);
                if (user is null)
                {
                    response.ErrorMessage = "Usuario no encontrado";
                    return response;
                }

                //Validar si existe el rol

                var roleExists = await roleManager.RoleExistsAsync(roleName);
                if (!roleExists)
                {
                    response.ErrorMessage = "Rol no encontrado";
                    return response;
                }

                // Verificar si el usuario ya tiene el rol
                if (await userManager.IsInRoleAsync(user, roleName))
                {
                    response.ErrorMessage = "El usuario ya tiene asignado este rol";
                    return response;
                }

                var resultado = await userManager.AddToRoleAsync(user, roleName);

                if (resultado.Succeeded)
                {
                    response.Success = true;
                }
                else
                {
                    response.ErrorMessage = string.Join(" ", resultado.Errors.Select(x => x.Description).ToArray());
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al registrar el usuario.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponse> RevokeUserRoles(string userId)
        {
            var response = new BaseResponse();
            try
            {
                //Validar si existe el usuario
                var user = await userManager.FindByIdAsync(userId);
                if (user is null)
                {
                    response.ErrorMessage = "Usuario no encontrado";
                    return response;
                }
                var roles = await userManager.GetRolesAsync(user);
                var resultado = await userManager.RemoveFromRolesAsync(user, roles);

                if (resultado.Succeeded)
                {
                    response.Success = true;
                }
                else
                {
                    response.ErrorMessage = string.Join(" ", resultado.Errors.Select(x => x.Description).ToArray());
                    logger.LogWarning(response.ErrorMessage);
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al registrar el usuario.";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
    }
}
