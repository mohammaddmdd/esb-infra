using BTM.Domain.CashingChequeTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    internal class CashingChequeConfiguration : IEntityTypeConfiguration<CashingChequeTransaction>
    {
        public void Configure(EntityTypeBuilder<CashingChequeTransaction> builder)
        {

            #region CashingChequeTransaction

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasDatabaseName("IX_CashingChequeTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasDatabaseName("IX_CashingChequeTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasDatabaseName("IX_CashingChequeTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasDatabaseName("IX_CashingChequeTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasDatabaseName("IX_CashingChequeTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasDatabaseName("IX_CashingChequeTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.SayadId })
               .HasDatabaseName("IX_CashingChequeTransaction_SayadId");

            builder
               .HasIndex(a => new { a.HolderIban })
               .HasDatabaseName("IX_CashingChequeTransaction_HolderIban");



            builder
               .HasIndex(a => new { a.TransactionType })
               .HasDatabaseName("IX_CashingChequeTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasDatabaseName("IX_CashingChequeTransaction_RsCode");


            builder.ToTable("CASHINGCHEQUETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.HolderIban).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SayadId).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.DepositNumber).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.Amount).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.DueDate).HasColumnType("VARCHAR2").HasMaxLength(100) ;
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(4000);
            builder.Property(p => p.MetaData).HasColumnType("NCLOB").IsUnicode();
            #endregion

        }
    }
}
