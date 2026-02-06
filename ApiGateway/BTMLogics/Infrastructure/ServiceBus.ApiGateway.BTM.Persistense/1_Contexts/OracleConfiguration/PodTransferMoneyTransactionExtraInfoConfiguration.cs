using BTM.Domain.PodTransferMoneyTransactions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class PodTransferMoneyTransactionExtraInfoConfiguration : IEntityTypeConfiguration<PodTransferMoneyTransactionExtraInfo>
    {
        public void Configure(EntityTypeBuilder<PodTransferMoneyTransactionExtraInfo> builder)
        {
            #region PodTransferMoneyExtraInfoTransactions 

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

            builder.ToTable("PODTRANSFERMONEYEXTRAINFOTRANSACTIONS");
            builder.Property(p => p.SourceIban).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationIban).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.ReceiverFullName).HasColumnType("VARCHAR2(100 CHAR)");
            builder.Property(p => p.DocumentItemRelateBranchCode).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DocumentItemRelateBranchName).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.FirstName).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.LastName).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.SenderFullName).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.DetailTypeId).HasColumnType("NUMBER(10)");
            builder.Property(p => p.DetailType).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.SenderFirstName).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.SenderLastName).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.PaymentBillNumber).HasColumnType("VARCHAR2").HasMaxLength(400);
            builder.Property(p => p.IsCash).HasColumnType("NUMBER(10)");
            builder.Property(p => p.RequestNationalCode).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.TransactionType).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(250);

            #endregion
        }
    }
}