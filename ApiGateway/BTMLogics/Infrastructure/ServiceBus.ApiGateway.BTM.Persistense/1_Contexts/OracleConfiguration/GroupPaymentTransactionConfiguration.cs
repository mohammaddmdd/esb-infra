using BTM.Domain.GroupPaymentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class GroupPaymentTransactionConfiguration : IEntityTypeConfiguration<GroupPaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<GroupPaymentTransaction> builder)
        {

            #region GroupPaymentTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_GroupPaymentTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_GroupPaymentTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_GroupPaymentTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_GroupPaymentTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_GroupPaymentTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_GroupPaymentTransactions_BaseDateTime");

            builder.ToTable("GROUPPAYMENTTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.CustomerNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SourceDeposit).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.RefundDeposit).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.DiscountPercent).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.SourceDepositCommission).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.SourceFilePath).HasColumnType("VARCHAR2").HasMaxLength(800);
            builder.Property(p => p.DestinationFilePath).HasColumnType("VARCHAR2").HasMaxLength(800);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.RecordErrorsList).HasColumnType("NCLOB");
            builder.Property(p => p.Checksum).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.FileName).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(255);
            builder.Property(p => p.Billnumber).HasColumnType("VARCHAR2").HasMaxLength(255);

            #endregion

        }
    }
}
