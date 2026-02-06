using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class TransactionMappingConfiguration : IEntityTypeConfiguration<TransactionMapping>
    {
        public void Configure(EntityTypeBuilder<TransactionMapping> builder)
        {

            builder.HasIndex(a => new { a.SequenceNumber, a.TransactionDate, a.ClientId, a.InternalRefnumber, a.InternalSequenceCounter })
                .HasDatabaseName("IX_SequenceNumber&TransactionDate&ClientId").IsUnique();
            builder.Property(p => p.TransactionId).HasMaxLength(100);

            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.InternalRefnumber).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.InternalSequenceCounter).HasDefaultValue("0").IsRequired();
        }
    }
}
