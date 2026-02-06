using BTM.Domain.BillChargeTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class BillChargeTransactionConfiguration : IEntityTypeConfiguration<BillChargeTransaction>
    {
        public void Configure(EntityTypeBuilder<BillChargeTransaction> builder)
        {
            #region BillChargeTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_BillChargeTransaction_TransactionId");

            builder
              .HasIndex(a => new { a.TransactionType })
              .HasDatabaseName("IX_BillChargeTransaction_TransactionType");

            builder
              .HasIndex(a => new { a.Guid })
              .HasDatabaseName("IX_BillChargeTransaction_Guid")
              .HasFilter("[Guid] IS NOT NULL");

            builder
                .HasIndex(a => new { a.PaymentId })
                .HasDatabaseName("IX_BillChargeTransaction_PaymentId")
                .HasFilter("[PaymentId] IS NOT NULL");

            builder
                .HasIndex(a => new { a.BillId })
                .HasDatabaseName("IX_BillChargeTransaction_BillId")
                .HasFilter("[BillId] IS NOT NULL");

            builder
                .HasIndex(a => new { a.TraceNo })
                .HasDatabaseName("IX_BillChargeTransaction_TraceNo")
                .HasFilter("[TraceNo] IS NOT NULL");

            builder
                .HasIndex(a => new { a.ReferenceNo })
                .HasDatabaseName("IX_BillChargeTransaction_ReferenceNo")
                .HasFilter("[ReferenceNo] IS NOT NULL");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_BillChargeTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_BillChargeTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_BillChargeTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_BillChargeTransaction_BaseDateTime");

            builder.ToTable("BILLCHARGETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Guid).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.RequestDate).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.RequestTime).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.BranchIndex).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.RegionIndex).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Amount).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.BillId).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.PaymentId).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.Period).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.OrganizationType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.FileNumber).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.CompanyCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.PAN).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.ReferenceNo).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.TraceNo).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.TerminalType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ReceivedDt).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.jwtToken).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.TerminalId).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.Rial).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();

            #endregion

        }
    }
}
