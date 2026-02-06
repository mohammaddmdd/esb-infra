using BTM.Domain.CashInChequeTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class CashInChequeConfiguration : IEntityTypeConfiguration<CashInChequeTransaction>
    {
        public void Configure(EntityTypeBuilder<CashInChequeTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CashInCheque_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CashInCheque_TrxType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CashInCheque_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CashInCheque_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CashInCheque_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CashInCheque_BaseDateTime");

            builder
                .HasIndex(a => new { a.ReferenceNumber })
                .HasName("IX_CashInCheque_RefNumber");

            builder
                .HasIndex(a => new { a.ErrorCode })
                .HasName("IX_CashInCheque_ErrorCode");

            builder
                .HasIndex(a => new { a.SourceIban })
                .HasName("IX_CashInCheque_SourceIban");

            builder
                .HasIndex(a => new { a.DestinationIban })
                .HasName("IX_CashInCheque_DestIban");

            builder
                .HasIndex(a => new { a.CashType })
                .HasName("IX_CashInCheque_CashType");

            builder.ToTable("CASHINCHEQUETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.DestinationIban).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SourceIban).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SayadId).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.IsSuccess).HasColumnType("NUMBER(1)").IsRequired(true);
            builder.Property(p => p.TransactionType).IsRequired(true);
            builder.Property(p => p.RsCode).IsRequired(true);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.FlowIndex).IsRequired(true);
            builder.Property(p => p.RequestZone).IsRequired(false);
            builder.Property(p => p.CashType).HasColumnType("VARCHAR2").IsRequired(false).HasMaxLength(100);
        }
    }
}