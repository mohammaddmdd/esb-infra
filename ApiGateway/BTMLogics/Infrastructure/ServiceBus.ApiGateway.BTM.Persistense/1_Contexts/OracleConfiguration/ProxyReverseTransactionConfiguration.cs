using BTM.Domain.ProxyReverseTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ProxyReverseTransactionConfiguration : IEntityTypeConfiguration<ProxyReverseTransaction>
    {
        public void Configure(EntityTypeBuilder<ProxyReverseTransaction> builder)
        {
            #region ProxyReverseTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ProxyReverseTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_ProxyReverseTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_ProxyReverseTransaction_RequestId");

            builder.ToTable("PROXYREVERSETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.RequestUrl).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ResponseBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion

        }
    }
}
