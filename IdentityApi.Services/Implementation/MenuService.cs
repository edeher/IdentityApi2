using AutoMapper;
using IdentityApi.Dto.Request;
using IdentityApi.Dto.Response;
using IdentityApi.Entities;
using IdentityApi.Repositories.Interfaces;
using IdentityApi.Services.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;

namespace IdentityApi.Services.Implementation
{
    public class MenuService : IMenuService
    {
        private readonly IMenuRepository repository;
        private readonly ILogger<MenuService> logger;
        private readonly IMapper mapper;
        private readonly UserManager<CustomUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;

        public MenuService(
            IMenuRepository repository,
            ILogger<MenuService> logger,
            IMapper mapper,
            UserManager<CustomUser> userManager,
            RoleManager<IdentityRole> roleManager
            )
        {
            this.repository = repository;
            this.logger = logger;
            this.mapper = mapper;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }
        public async Task<BaseResponseGeneric<int>> AddAsync(MenuRequestDto request)
        {
            var response = new BaseResponseGeneric<int>();
            try
            {
                var roles = new List<MenuRole>();

                var menuDb = new Menu
                {
                    DisplayName = request.DisplayName,
                    IdAplication = request.IdAplication,
                    ParentMenuId = request.ParentMenuId == 0 ? null : request.ParentMenuId
                };
                response.Data = await repository.AddAsync(menuDb);

                foreach (var item in request.IdRoles)
                {
                    roles.Add(new MenuRole { IdMenu = menuDb.Id, IdRole = item });
                }
                menuDb.MenuRoles = roles;
                await repository.UpdateAsync();

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al añadir la información";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
        public async Task<BaseResponseGeneric<ICollection<MenuResponseDto>>> GetByAplicationAsync(int idAplication, string email)
        {
            var response = new BaseResponseGeneric<ICollection<MenuResponseDto>>();
            try
            {
                var person = await userManager.Users.Where(x => x.Email == email).FirstOrDefaultAsync();
                IList<string> roles = new List<string>();
                if (person is not null)
                {
                    roles = await userManager.GetRolesAsync(person);
                }
                else
                {
                    response.ErrorMessage = "No existe el usuario.";
                    return response;
                }
                //var menusDb = await repository.GetByIdAplicationAsync(idAplication);
                var roleIds = new List<string>();
                foreach (var role in roles)
                {
                    var roleEntity = await roleManager.FindByNameAsync(role);
                    if (roleEntity != null)
                    {
                        roleIds.Add(roleEntity.Id);
                    }
                }

                // Filtrar menús que coincidan con la aplicación y roles del usuario
                var menusDb = await repository.GetMenusByApplicationAndRolesAsync(idAplication, roleIds);

                if (menusDb.Count > 0)
                {
                    response.Data = mapper.Map<ICollection<MenuResponseDto>>(menusDb);
                    response.Success = true;
                }
                else
                {
                    response.ErrorMessage = $"No hay menús asignados a la aplicación con id {idAplication}.";
                }
            }
            catch (Exception ex)
            {
                response.ErrorMessage = "Ocurrió un error al añadir la información";
                logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
            }
            return response;
        }
    }
}
