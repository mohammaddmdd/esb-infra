using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class HistoryConfiguration : IEntityTypeConfiguration<History>
    {
        public void Configure(EntityTypeBuilder<History> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.Histories");

            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.EntityId).HasMaxLength(100).HasConversion(s => s.ToUpper(), v => v.ToUpper());
            builder.Property(p => p.Action).HasMaxLength(100);
            builder.Property(p => p.ReferenceId).HasMaxLength(3999);
            builder.Property(p => p.EntityType).HasMaxLength(500);

			builder.HasIndex(p => p.EntityType);
			builder.HasIndex(p => p.UserId);
			builder.HasIndex(p => p.Date);
		}
    }
}
