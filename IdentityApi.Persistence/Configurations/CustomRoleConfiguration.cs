using IdentityApi.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityApi.Persistence.Configurations
{
    public class CustomRoleConfiguration : IEntityTypeConfiguration<CustomRole>
    {
        public void Configure(EntityTypeBuilder<CustomRole> builder)
        {
            //builder.HasKey(x => x.Id);
        }
    }
}
