using IdentityApi.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IdentityApi.Persistence.Seeders
{
    public class UserDataSeeder
    {
        private readonly IServiceProvider service;
        private readonly ApplicationDbContext context;

        public UserDataSeeder(IServiceProvider service,ApplicationDbContext context)
        {
            this.service = service;
            this.context = context;
        }
        public async Task SeedAsync()
        {
            //User repository
            var userManager = service.GetRequiredService<UserManager<CustomUser>>();
            //Role repository
            var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();
            //Creating roles
            var adminRole = new IdentityRole(Constants.RoleAdmin);
            var customerRole = new IdentityRole(Constants.RoleCustomer);

            if (!await roleManager.RoleExistsAsync(Constants.RoleAdmin))
                await roleManager.CreateAsync(adminRole);

            if (!await roleManager.RoleExistsAsync(Constants.RoleCustomer))
                await roleManager.CreateAsync(customerRole);

            #region Admin
            //Admin user
            var adminUser = new CustomUser()
            {
                FirstName = "System",
                LastName = "Administrator",
                UserName = "admin@gmail.com",
                Email = "admin@gmail.com",
                PhoneNumber = "123456789",
                EmailConfirmed = true
            };

            var persona = new Person
            {
                Name = "Tipo x"
            };

            // Guarda la entidad Persona en la base de datos
            context.Set<Person>().Add(persona);

            var sede = new Sede
            {
                Description = "sede y"
            };
            context.Set<Sede>().Add(sede);
            #endregion

            #region Customer
            //Admin user
            var customerUser = new CustomUser()
            {
                FirstName = "System",
                LastName = "Customer",
                UserName = "customer@gmail.com",
                Email = "customer@gmail.com",
                PhoneNumber = "123456789",
                EmailConfirmed = true
            };

            var persona2 = new Person
            {
                Name = "Tipo customer"
            };

            // Guarda la entidad Persona en la base de datos
            context.Set<Person>().Add(persona);
            context.Set<Person>().Add(persona2);

            var sede2 = new Sede
            {
                Description = "sede customer"
            };
            context.Set<Sede>().Add(sede);
            context.Set<Sede>().Add(sede2);
            #endregion

            await context.SaveChangesAsync();

            adminUser.IdPerson = persona.Id;
            adminUser.IdSede = sede.Id;

            customerUser.IdPerson=persona2.Id;
            customerUser.IdSede=sede2.Id;

            if (await userManager.FindByEmailAsync("admin@gmail.com") is null)
            {
                var result = await userManager.CreateAsync(adminUser, "Admin1234*");
                if (result.Succeeded)
                {
                    // Obtenemos el registro del usuario
                    adminUser = await userManager.FindByEmailAsync(adminUser.Email);
                    // Aqui agregamos el Rol de Administrador para el usuario Admin
                    if (adminUser is not null)
                        await userManager.AddToRoleAsync(adminUser, Constants.RoleAdmin);
                }
            }

            if (await userManager.FindByEmailAsync("customer@gmail.com") is null)
            {
                var result = await userManager.CreateAsync(customerUser, "Aa123456!");
                if (result.Succeeded)
                {
                    // Obtenemos el registro del usuario
                    customerUser = await userManager.FindByEmailAsync(customerUser.Email);
                    // Aqui agregamos el Rol de Administrador para el usuario Admin
                    if (customerUser is not null)
                        await userManager.AddToRoleAsync(customerUser, Constants.RoleCustomer);
                }
            }
        }
    }
}
