using BTM.Domain.SatnaB2CTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class SatnaB2CTransactionConfiguration : IEntityTypeConfiguration<SatnaB2CTransaction>
    {
        public void Configure(EntityTypeBuilder<SatnaB2CTransaction> builder)
        {
            #region SatnaB2CTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_SatnaB2CTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_SatnaB2CTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_SatnaB2CTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CSatnaB2CTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_SatnaB2CTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_SatnaB2CTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.Amount).HasMaxLength(50);
            builder.Property(p => p.SourceAccount).HasMaxLength(50);
            builder.Property(p => p.DetailType).HasMaxLength(50);
            builder.Property(p => p.RecieverFamilyNameOrCompanyName).HasMaxLength(250);
            builder.Property(p => p.RecieverNameOrCompanyType).HasMaxLength(250);
            builder.Property(p => p.DestinationIban).HasMaxLength(50);
            builder.Property(p => p.InstructionId).HasMaxLength(250);
            builder.Property(p => p.RecieverNationalCode).HasMaxLength(50);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.Branch).HasMaxLength(20);
            builder.Property(p => p.TransactionNumber).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
