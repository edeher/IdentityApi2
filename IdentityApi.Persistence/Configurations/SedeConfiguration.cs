using IdentityApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityApi.Persistence.Configurations
{
    public class SedeConfiguration : IEntityTypeConfiguration<Sede>
    {
        public void Configure(EntityTypeBuilder<Sede> builder)
        {
            builder.HasKey(x => x.Id);
            // Relación con SedeAplication (uno a muchos)
            builder.HasMany(s => s.SedeAplications)
                .WithOne(sa => sa.Sede)
                .HasForeignKey(sa => sa.IdSede);
        }
    }
}
