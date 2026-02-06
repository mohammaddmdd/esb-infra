using Microsoft.EntityFrameworkCore;
using Simulator.Shared.Models.EntityModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
    {
        public void Configure(EntityTypeBuilder<ApiKey> builder)
        {
            builder.ToTable("ApiKey");
            builder.Property(m => m.Value).HasMaxLength(50).IsRequired();
            builder.HasIndex(m => m.Value).IsUnique();
        }
    }
}
