using IdentityApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityApi.Persistence.Configurations
{
    public class UserAplicationConfiguration : IEntityTypeConfiguration<UserAplication>
    {
        public void Configure(EntityTypeBuilder<UserAplication> builder)
        {
            builder.HasKey(x => new { x.IdUser, x.IdAplication });
            // Configurar la relación con AspNetUsers
            builder.HasOne(ua => ua.User)
                   .WithMany(u => u.UserAplications)
                   .HasForeignKey(ua => ua.IdUser);

            // Configurar la relación con Aplication
            builder.HasOne(ua => ua.Aplication)
                   .WithMany(a => a.UserAplications)
                   .HasForeignKey(ua => ua.IdAplication);
        }
    }
}
