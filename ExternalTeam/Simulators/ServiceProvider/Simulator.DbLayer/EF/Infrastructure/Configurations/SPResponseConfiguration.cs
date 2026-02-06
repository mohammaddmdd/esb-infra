using Microsoft.EntityFrameworkCore;
using Simulator.Shared.Models.EntityModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class SPResponseConfiguration : IEntityTypeConfiguration<SPResponse>
    {
        public void Configure(EntityTypeBuilder<SPResponse> builder)
        {
            builder.ToTable("SPResponse");
            builder.Property(m => m.KeyCell).HasMaxLength(5000).IsRequired();
            builder.Property(m => m.KeyValue);
        }
    }
}
