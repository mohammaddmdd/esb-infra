using BTM.Domain.FinalizePublishPromissoryTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class FinalizePublishPromissoryTransactionConfiguration : IEntityTypeConfiguration<FinalizePublishPromissoryTransaction>
    {
        public void Configure(EntityTypeBuilder<FinalizePublishPromissoryTransaction> builder)
        {

            #region FinalizePublishPromissoryTransaction

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasName("IX_FinalizePromissoryTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_FinalizePromissoryTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_FinalizePromissoryTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_FinalizePromissoryTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_FinalizePromissoryTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_FinalizePromissoryTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_FinalizePromissoryTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_FinalizePromissoryTransaction_RsCode");

            builder
              .HasIndex(a => new { a.SaftehRequestId })
              .HasName("IX_FinalizePromissoryTransaction_SaftehRequestId");

            builder
             .HasIndex(a => new { a.PromissoryId })
             .HasName("IX_FinalizePromissoryTransaction_PromissoryId");

            builder
           .HasIndex(a => new { a.PaymentId })
           .HasName("IX_FinalizePromissoryTransaction_PaymentId");


            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.SaftehRequestId).HasMaxLength(500);
            builder.Property(p => p.ClientInfo).HasMaxLength(4000);
            builder.Property(p => p.PromissoryId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);

            #endregion
        }
    }
}
