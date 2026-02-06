using BTM.Domain.CreateToGrantLoanTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class CreateToGrantLoanTransactionConfiguration : IEntityTypeConfiguration<CreateToGrantLoanTransaction>
    {
        public void Configure(EntityTypeBuilder<CreateToGrantLoanTransaction> builder)
        {
            #region CreateToGrantLoanTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CreateToGrantLoanTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CreateToGrantLoanTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CreateToGrantLoanTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CreateToGrantLoanTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CreateToGrantLoanTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CreateToGrantLoanTransactions_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.LoanTypeCode).HasMaxLength(50);
            builder.Property(p => p.ManualId).HasMaxLength(50);
            builder.Property(p => p.GrantDepositNumber).HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion
        }
    }
}
