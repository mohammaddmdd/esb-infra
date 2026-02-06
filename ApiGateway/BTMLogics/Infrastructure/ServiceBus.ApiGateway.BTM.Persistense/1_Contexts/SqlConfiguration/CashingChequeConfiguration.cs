using BTM.Domain.CashingChequeTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.VisualBasic;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    internal class CashingChequeConfiguration : IEntityTypeConfiguration<CashingChequeTransaction>
    {
        public void Configure(EntityTypeBuilder<CashingChequeTransaction> builder)
        {

            builder
               .HasIndex(a => new { a.IsSuccess })
                           .HasDatabaseName("IX_CashingChequeTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasDatabaseName("IX_CashingChequeTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasDatabaseName("IX_CashingChequeTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasDatabaseName("IX_CashingChequeTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasDatabaseName("IX_CashingChequeTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.SayadId })
               .HasDatabaseName("IX_CashingChequeTransaction_SayadId");

            builder
               .HasIndex(a => new { a.HolderIban })
               .HasDatabaseName("IX_CashingChequeTransaction_HolderIban");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasDatabaseName("IX_CashingChequeTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasDatabaseName("IX_CashingChequeTransaction_RsCode");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.HolderIban).HasMaxLength(100);
            builder.Property(p => p.SayadId).HasMaxLength(100);
            builder.Property(p => p.DepositNumber).HasMaxLength(100);
            builder.Property(p => p.Amount).HasMaxLength(100);
            builder.Property(p => p.DueDate).IsRequired(false);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.InsertDate).IsRequired(true);
            builder.Property(p => p.BaseDateTime).IsRequired(false);
            builder.Property(p => p.CreateDateTime).IsRequired(true);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.MetaData).HasMaxLength(4000);
            builder.Property(p => p.RsCode).IsRequired(true);
            builder.Property(p => p.FlowIndex).IsRequired(true);
            builder.Property(p => p.RequestZone).IsRequired(false);
        }
    }
}