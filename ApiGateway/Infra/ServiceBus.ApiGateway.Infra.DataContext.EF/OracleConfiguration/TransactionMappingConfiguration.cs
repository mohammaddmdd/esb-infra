using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class TransactionMappingConfiguration : IEntityTypeConfiguration<TransactionMapping>
    {
        public void Configure(EntityTypeBuilder<TransactionMapping> builder)
        {

            builder.HasIndex(a => new { a.SequenceNumber, a.TransactionDate, a.ClientId, a.InternalRefnumber, a.InternalSequenceCounter })
                .HasDatabaseName("IX_SequenceNumber_TransactionDate_ClientId").IsUnique();
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();

            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.InternalRefnumber).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.InternalSequenceCounter).HasDefaultValue("0").IsRequired();
        }
    }
}
