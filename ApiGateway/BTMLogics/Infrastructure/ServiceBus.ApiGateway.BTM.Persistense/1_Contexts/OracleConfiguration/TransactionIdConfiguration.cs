using BTM.Domain.TransactionIds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class TransactionIdConfiguration : IEntityTypeConfiguration<TransactionId>
    {
        public void Configure(EntityTypeBuilder<TransactionId> builder)
        {
            #region TransactionId

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_TransactionId_InsertDate");

            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(450).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.ToTable("TRANSACTIONIDS");

            #endregion

        }
    }
}
