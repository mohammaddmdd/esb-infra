using BTM.Domain.PodTransferMoneyTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class PodTransferMoneyTransactionExtraInfoConfiguration : IEntityTypeConfiguration<PodTransferMoneyTransactionExtraInfo>
    {
        public void Configure(EntityTypeBuilder<PodTransferMoneyTransactionExtraInfo> builder)
        {
            #region PodTransferMoneyExtraInfo   

            builder
                .HasKey(e => e.Id)
                .HasName("PK_PodTransferMoneyExtraInfo");

            builder
              .HasOne(p => p.PodTransferMoneyTransaction)
              .WithOne(b => b.PodTransferMoneyExtraInfoTransactions);

            builder
                .HasIndex(a => new { a.DetailType })
                .HasName("IX_PodTransferMoneyExtraInfo_DetailType");

            builder
                 .HasIndex(a => new { a.SourceIban })
                 .HasName("IX_PodTransferMoneyExtraInfo_SourceIban");

            builder
                .HasIndex(a => new { a.PodTransferMoneyTransactionId })
                .HasName("IX_PodTransferMoneyExtraInfo_PodTransferMoneyTransactionId");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PodTransferMoneyExtraInfo_InsertDate");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_PodTransferMoneyExtraInfo_BaseDateTime");


            builder.Property(p => p.SourceIban).HasMaxLength(50);
            builder.Property(p => p.DestinationIban).HasMaxLength(50);
            builder.Property(p => p.ReceiverFullName).HasMaxLength(100);
            builder.Property(p => p.DocumentItemRelateBranchCode).HasMaxLength(10);
            builder.Property(p => p.DocumentItemRelateBranchName).HasMaxLength(100);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(250);
            builder.Property(p => p.FirstName).HasMaxLength(100);
            builder.Property(p => p.LastName).HasMaxLength(100);
            builder.Property(p => p.SenderFullName).HasMaxLength(200);
            builder.Property(p => p.DetailTypeId);
            builder.Property(p => p.DetailType).HasMaxLength(50);
            builder.Property(p => p.SenderFirstName).HasMaxLength(200);
            builder.Property(p => p.SenderLastName).HasMaxLength(200);
            builder.Property(p => p.PaymentBillNumber).HasMaxLength(400);
            builder.Property(p => p.IsCash);
            builder.Property(p => p.RequestNationalCode).HasMaxLength(50);
            builder.Property(p => p.TransactionType).HasMaxLength(200);
            builder.Property(p => p.TransactionId).HasMaxLength(250);

            #endregion
        }
    }
}
