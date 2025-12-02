using IdentityApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityApi.Persistence.Configurations
{
    public class MenuRoleConfiguration : IEntityTypeConfiguration<MenuRole>
    {
        public void Configure(EntityTypeBuilder<MenuRole> builder)
        {
            builder.HasKey(x => new { x.IdMenu, x.IdRole });
            // Configurar la relación con menu
            builder.HasOne(ua => ua.Menu)
                   .WithMany(u => u.MenuRoles)
                   .HasForeignKey(ua => ua.IdMenu);

            // Configurar la relación con role
            builder.HasOne(ua => ua.Role)
                   .WithMany(a => a.MenuRoles)
                   .HasForeignKey(ua => ua.IdRole);
        }
    }
}
