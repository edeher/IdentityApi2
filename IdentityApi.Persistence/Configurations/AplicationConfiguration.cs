using IdentityApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityApi.Persistence.Configurations
{
    internal class AplicationConfiguration : IEntityTypeConfiguration<Aplication>
    {
        public void Configure(EntityTypeBuilder<Aplication> builder)
        {
            builder.HasKey(x => x.Id);
            // Relación con SedeAplication (uno a muchos)
            builder.HasMany(a => a.SedeAplications)
                .WithOne(sa => sa.Aplication)
                .HasForeignKey(sa => sa.IdAplication);
        }
    }
}
