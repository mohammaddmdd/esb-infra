using BTM.Domain.PodTransferMoneyTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class PodTransferMoneyTransactionConfiguration : IEntityTypeConfiguration<PodTransferMoneyTransaction>
    {
        public void Configure(EntityTypeBuilder<PodTransferMoneyTransaction> builder)
        {

            #region PodTransferMoney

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
                .HasName("IX_PodTransferMoneyTransaction_InsertDate");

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

            builder.ToTable("PODTRANSFERMONEYTRANSACTIONS");
            builder.Property(p => p.SrcUserId).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.ToolCode).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.ToolId).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Description).HasColumnType("NCLOB");
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.Status).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.UniqueId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Type).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.PodDescription).HasColumnType("NCLOB");
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.RequestDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.TransferDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CancelDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.ToolCodeType).HasColumnType("NUMBER(10)");
            builder.Property(p => p.SrcDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.SrcToolCode).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SrcToolId).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.DetailType).HasColumnType("VARCHAR2").HasMaxLength(150);
            builder.Property(p => p.PaymentId).HasColumnType("VARCHAR2").HasMaxLength(150);

            #endregion

        }
    }
}