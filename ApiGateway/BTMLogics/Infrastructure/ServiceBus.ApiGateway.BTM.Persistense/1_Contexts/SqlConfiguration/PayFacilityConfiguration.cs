using BTM.Domain.PayFacilityTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PayFacilityConfiguration : IEntityTypeConfiguration<PayFacilityTransaction>
    {
        public void Configure(EntityTypeBuilder<PayFacilityTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PayFacilityTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_PayFacilityTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_PayFacilityTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_PayFacilityTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_PayFacilityTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_PayFacilityTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_PayFacilityTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_PayFacilityTransaction_RsCode");

            builder
               .HasIndex(a => new { a.UserId })
               .HasName("IX_PayFacilityTransaction_UserId");

            builder
               .HasIndex(a => new { a.BankAccount })
               .HasName("IX_PayFacilityTransaction_BankAccount");

            builder
               .HasIndex(a => new { a.FacilityType })
               .HasName("IX_PayFacilityTransaction_FacilityType");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.UserId).HasMaxLength(250);
            builder.Property(p => p.BankAccount).HasMaxLength(100);
            builder.Property(p => p.FacilityType).HasMaxLength(250);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.SourceDepositNumber).HasMaxLength(100);
        }
    }
}