using BTM.Domain.BcpTopupTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class BcpTopupTransactionConfiguration : IEntityTypeConfiguration<BcpTopupTransaction>
    {
        public void Configure(EntityTypeBuilder<BcpTopupTransaction> builder)
        {

            #region BcpTopupTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_BcpTopupTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_BcpTopupTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_BcpTopupTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_BcpTopupTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_BcpTopupTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_BcpTopupTransactions_BaseDateTime");

            builder.ToTable("BCPTOPUPTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.Guid).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Sender).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.JwtToken).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ProductId).HasColumnType("VARCHAR2").HasMaxLength(10).IsUnicode();
            builder.Property(p => p.PAN).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.MobileNumber).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.ChargeMobileNumber).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.TraceNo).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ReferenceNo).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.RequestDate).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.RequestTime).HasColumnType("VARCHAR2").HasMaxLength(20).IsUnicode();
            builder.Property(p => p.TerminalType).HasColumnType("VARCHAR2").HasMaxLength(10).IsUnicode();
            builder.Property(p => p.TerminalCode).HasColumnType("VARCHAR2").HasMaxLength(10).IsUnicode();
            builder.Property(p => p.ReceivedDt).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.Amount).HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ChargeType).HasMaxLength(10).IsUnicode();
            builder.Property(p => p.TopupType).HasMaxLength(10).IsUnicode();
            builder.Property(p => p.OperatorId).HasMaxLength(10).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion

        }
    }
}
