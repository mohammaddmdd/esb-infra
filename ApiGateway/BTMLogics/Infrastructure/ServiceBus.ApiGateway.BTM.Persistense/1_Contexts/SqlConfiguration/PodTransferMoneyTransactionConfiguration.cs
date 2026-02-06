using BTM.Domain.PodTransferMoneyTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PodTransferMoneyTransactionConfiguration : IEntityTypeConfiguration<PodTransferMoneyTransaction>
    {
        public void Configure(EntityTypeBuilder<PodTransferMoneyTransaction> builder)
        {

            #region PodTransferMoney

            builder.HasIndex(m => m.Id)
                .HasName("IX_PodTransferMoneyTransaction_Id").IsUnique().IsClustered(false);

            builder.HasIndex(m => m.Amount)
                .HasName("IX_PodTransferMoneyTransaction_Amount").IsUnique(false);

            builder.HasIndex(m => m.TransactionType)
                .HasName("IX_PodTransferMoneyTransaction_TransactionType").IsUnique(false);

            builder.HasIndex(a => new { a.TransactionId })
                .HasName("IX_PodTransferMoneyTransaction_TransactionId").IsUnique(false);

            builder.HasIndex(a => new { a.UniqueId })
                .HasName("IX_PodTransferMoneyTransaction_UniqueId").IsUnique(false);

            builder.HasIndex(a => new { a.ReferenceNumber })
                 .HasName("IX_PodTransferMoneyTransaction_ReferenceNumber").IsUnique(false);

            builder.HasIndex(a => new { a.SrcUserId })
                .HasName("IX_PodTransferMoneyTransaction_SrcUserId").IsUnique(false);

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasName("IX_PodTransferMoneyTransaction_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PPodTransferMoneyTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_PodTransferMoneyTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_PodTransferMoneyTransaction_BaseDateTime");

            builder
             .HasIndex(a => new { a.IsSuccess })
             .HasName("IX_PodTransferMoneyTransaction_IsSuccess");

            builder
            .HasIndex(a => new { a.ToolCodeType })
            .HasName("IX_PodTransferMoneyTransaction_ToolCodeType").IsUnique(false);

            builder.Property(p => p.SrcUserId).HasMaxLength(250);
            builder.Property(p => p.ToolCode).HasMaxLength(250);
            builder.Property(p => p.ToolId).HasMaxLength(250);
            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Description).HasMaxLength(4000);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(250);
            builder.Property(p => p.Status).HasMaxLength(250);
            builder.Property(p => p.UniqueId).HasMaxLength(450);
            builder.Property(p => p.Type).HasMaxLength(250);
            builder.Property(p => p.PodDescription).HasMaxLength(4000);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.ToolCodeType);
            builder.Property(p => p.SrcDepositNumber).HasMaxLength(200);
            builder.Property(p => p.SrcToolCode).HasMaxLength(100);
            builder.Property(p => p.SrcToolId).HasMaxLength(100);
            builder.Property(p => p.DetailType).HasMaxLength(150);
            builder.Property(p => p.PaymentId).HasMaxLength(150);
            #endregion

        }
    }
}