using BTM.Domain.CommissionTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class CommissionTransactionConfiguration : IEntityTypeConfiguration<CommissionTransaction>
    {
        public void Configure(EntityTypeBuilder<CommissionTransaction> builder)
        {

            #region CommissionTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_CommissionTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_CommissionTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_CommissionTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_CommissionTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_CommissionTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_CommissionTransactions_BaseDateTime");

            builder.ToTable("COMMISSIONTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.DocumentitemType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DocumentitemValue).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.CommissionCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ReceiveOrReverse).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.DocumentNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ErrorCode).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.MetaData).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ReturnOnlyCommissionAmount).HasColumnType("NUMBER(1)");


            #endregion


        }
    }
}
