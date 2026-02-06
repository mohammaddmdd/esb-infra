using BTM.Domain.OpeningLongTermDepositTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    internal class OpeningLongTermDepositConfiguration : IEntityTypeConfiguration<OpeningLongTermDepositTransaction>
    {
        public void Configure(EntityTypeBuilder<OpeningLongTermDepositTransaction> builder)
        {

            builder
               .HasIndex(a => new { a.IsSuccess })
                           .HasDatabaseName("IX_OpeningLongTermDepositTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.DepositNumber })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_DepositNumber");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_RsCode");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.InsertDate).IsRequired(true);
            builder.Property(p => p.BaseDateTime).IsRequired(false);
            builder.Property(p => p.CreateDateTime).IsRequired(true);
            builder.Property(p => p.RsCode).IsRequired(true);
            builder.Property(p => p.FlowIndex).IsRequired(true);
            builder.Property(p => p.RequestZone).IsRequired(false);
            builder.Property(p => p.CustomerNumber).HasMaxLength(200);
            builder.Property(p => p.DeposType).HasMaxLength(200);
            builder.Property(p => p.SourceDeposit).HasMaxLength(200);
            builder.Property(p => p.DestDeposit).HasMaxLength(200);
            builder.Property(p => p.Amount).HasMaxLength(200);
            builder.Property(p => p.PayaTransactionId).HasMaxLength(200);
            builder.Property(p => p.DepositNumber).HasMaxLength(200);
            builder.Property(p => p.Iban).HasMaxLength(200);
            builder.Property(p => p.EndToEndId).HasMaxLength(200);
            builder.Property(p => p.TransactionCode).HasMaxLength(200);
            builder.Property(p => p.MetaData).HasMaxLength(4000).IsUnicode();
        }
    }
}