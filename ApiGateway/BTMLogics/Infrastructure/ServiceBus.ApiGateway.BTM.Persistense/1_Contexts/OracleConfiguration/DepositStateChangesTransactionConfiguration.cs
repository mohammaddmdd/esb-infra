using BTM.Domain.DepositStateChangesTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class DepositStateChangesTransactionConfiguration : IEntityTypeConfiguration<DepositStateChangesTransaction>
    {
        public void Configure(EntityTypeBuilder<DepositStateChangesTransaction> builder)
        {

            #region DepositStateChangesTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_DepositStateChangesTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_DepositStateChangesTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_DepositStateChangesTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_DepositStateChangesTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_DepositStateChangesTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_DepositStateChangesTransaction_BaseDateTime");

            builder
                .HasIndex(a => new { a.TrackingCode })
                .HasDatabaseName("IX_DepositStateChangesTransaction_TrackingCode");

            builder.ToTable("DEPOSITSTATECHANGESTRANSACTION");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.AccountNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.DueDate).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.LetterNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.PersonCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.BlockLetterNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.LetterCause).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.BlockTypes).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.BlockOrUnBlockLetterId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.Port).HasColumnType("VARCHAR2").HasMaxLength(10);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BlockAmount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.BlockedAmount).HasColumnType("NUMBER(18,2)").IsRequired(false);
            builder.Property(p => p.WithdrawTraceNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DepositTraceNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Password).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.TraceNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();

            #endregion

        }
    }
}
