using IdentityApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityApi.Persistence.Configurations
{
    public class CustomUserConfiguration : IEntityTypeConfiguration<CustomUser>
    {
        public void Configure(EntityTypeBuilder<CustomUser> builder)
        {
            builder.HasOne(ua => ua.Person)
                   .WithMany(u => u.Users)
                   .HasForeignKey(ua => ua.IdPerson);

            builder.HasOne(ua => ua.Sede)
                   .WithMany(a => a.Users)
                   .HasForeignKey(ua => ua.IdSede);
        }
    }
}
