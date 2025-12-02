using IdentityApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityApi.Persistence.Configurations
{
    public class MenuConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> builder)
        {
            builder.HasKey(x => x.Id);
            // Configurar la relación autorreferente
            builder.HasOne(m => m.ParentMenu)          // Un menú tiene un menú padre
                   .WithMany(m => m.Children)          // Un menú puede tener muchos menús hijos
                   .HasForeignKey(m => m.ParentMenuId) // Clave foránea en ParentMenuId
                   .OnDelete(DeleteBehavior.Restrict); // Opcional: Evitar eliminación en cascada
                                                       // Configurar la relación con AspNetUsers
            builder.HasOne(ua => ua.Aplication)
                   .WithMany(u => u.Menus)
                   .HasForeignKey(ua => ua.IdAplication);
        }
    }
}
