using BTM.Domain.AssuranceTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class AssuranceEditTransactionConfiguration : IEntityTypeConfiguration<AssuranceEditTransaction>
    {
        public void Configure(EntityTypeBuilder<AssuranceEditTransaction> builder)
        {
            #region AssuranceEditTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_AssuranceEditTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_AssuranceEditTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.Serial })
                .HasName("IX_AssuranceEditTransaction_Serial")
                .HasFilter("[Serial] IS NOT NULL");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_AssuranceEditTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_AssuranceEditTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_AssuranceEditTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_AssuranceEditTransaction_BaseDateTime");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.InsuranceDate).HasMaxLength(30);
            builder.Property(p => p.InsuranceDeadLine).HasMaxLength(30);
            builder.Property(p => p.InsuranceNumber).HasMaxLength(500);
            builder.Property(p => p.InsuranceCompany).HasMaxLength(250);
            builder.Property(p => p.Serial).HasMaxLength(500);
            builder.Property(p => p.CustomerAccount).HasMaxLength(50);
            builder.Property(p => p.CustomerComment).HasMaxLength(4000);
            builder.Property(p => p.InsurerAccount).HasMaxLength(50);
            builder.Property(p => p.InsurerComment).HasMaxLength(4000);
            builder.Property(p => p.BankShare).HasMaxLength(50);
            builder.Property(p => p.BankAccount).HasMaxLength(50);
            builder.Property(p => p.BankComment).HasMaxLength(4000);
            builder.Property(p => p.TransactionCode).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion

        }
    }
}
