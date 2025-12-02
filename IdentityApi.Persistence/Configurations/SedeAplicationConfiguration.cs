using IdentityApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityApi.Persistence.Configurations
{
    public class SedeAplicationConfiguration : IEntityTypeConfiguration<SedeAplication>
    {
        public void Configure(EntityTypeBuilder<SedeAplication> builder)
        {
            builder.HasKey(x => new { x.IdSede, x.IdAplication });

            // Relación con Sede
            builder.HasOne(sa => sa.Sede)
                .WithMany(s => s.SedeAplications)
                .HasForeignKey(sa => sa.IdSede);

            // Relación con Aplication
            builder.HasOne(sa => sa.Aplication)
                .WithMany(a => a.SedeAplications)
                .HasForeignKey(sa => sa.IdAplication);
        }
    }
}
