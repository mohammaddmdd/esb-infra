using BTM.Domain.OpeningLongTermDepositTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    internal class OpeningLongTermDepositConfiguration : IEntityTypeConfiguration<OpeningLongTermDepositTransaction>
    {
        public void Configure(EntityTypeBuilder<OpeningLongTermDepositTransaction> builder)
        {

            #region OpeningLongTermDepositTransaction

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.DepositNumber })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_DepositNumber");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasDatabaseName("IX_OpeningLongTermDepositTransaction_RsCode");


            builder.ToTable("OPENINGLONGTERMDEPOSITTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CustomerNumber).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.DeposType).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.SourceDeposit).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.DestDeposit).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.Amount).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.PayaTransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.DepositNumber).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.Iban).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.EndToEndId).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(200);
            builder.Property(p => p.MetaData).HasColumnType("NCLOB").IsUnicode();
            #endregion
        }
    }
}

