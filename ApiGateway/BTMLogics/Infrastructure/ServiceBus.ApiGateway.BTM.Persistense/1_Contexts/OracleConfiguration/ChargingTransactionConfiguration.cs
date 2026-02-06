using BTM.Domain.ChargingTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class ChargingTransactionConfiguration : IEntityTypeConfiguration<ChargingTransaction>
    {
        public void Configure(EntityTypeBuilder<ChargingTransaction> builder)
        {
            #region ChargingTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ChargingTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_ChargingTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.Guid })
                .HasDatabaseName("IX_ChargingTransaction_Guid")
                .HasFilter("[Guid] IS NOT NULL");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_ChargingTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.ProductItems })
                .HasDatabaseName("IX_ChargingTransaction_ProductItems")
                .HasFilter("[ProductItems] IS NOT NULL");

            builder
                .HasIndex(a => new { a.TraceNo })
                .HasDatabaseName("IX_ChargingTransaction_TraceNo")
                .HasFilter("[TraceNo] IS NOT NULL");

            builder
                .HasIndex(a => new { a.ReferenceNo })
                .HasDatabaseName("IX_ChargingTransaction_ReferenceNo")
                .HasFilter("[ReferenceNo] IS NOT NULL");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_ChargingTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_ChargingTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_ChargingTransaction_BaseDateTime");

            builder.ToTable("CHARGINGTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.SerialNum).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Pin).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.TraceNo).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ReferenceNo).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ReceivedDt).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.Guid).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ProductItems).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.CompanyCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.PAN).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.RequestDate).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.RequestTime).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.BranchIndex).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.RegionIndex).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.TerminalType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.jwtToken).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.TerminalId).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();



            #endregion

        }
    }
}
