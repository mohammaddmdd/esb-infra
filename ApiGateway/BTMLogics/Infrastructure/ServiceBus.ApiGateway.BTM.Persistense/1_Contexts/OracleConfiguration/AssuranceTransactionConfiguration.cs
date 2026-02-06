using BTM.Domain.AssuranceTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class AssuranceTransactionConfiguration : IEntityTypeConfiguration<AssuranceTransaction>
    {
        public void Configure(EntityTypeBuilder<AssuranceTransaction> builder)
        {
            #region AssuranceTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_AssuranceTransaction_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_AssuranceTransaction_TransactionType");

            builder
                .HasIndex(a => new { a.Serial })
                .HasDatabaseName("IX_AssuranceTransaction_Serial")
                .HasFilter("[Serial] IS NOT NULL");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_AssuranceTransaction_InsertDate");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_AssuranceTransaction_IsSuccess");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_AssuranceTransaction_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_AssuranceTransaction_BaseDateTime");

            builder.ToTable("ASSURANCETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.InsuranceDate).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.InsuranceDeadLine).HasColumnType("VARCHAR2").HasMaxLength(30).IsUnicode();
            builder.Property(p => p.InsuranceNumber).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.InsuranceCompany).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.Serial).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.CustomerAccount).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.TransferBillNumber).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.CustomerComment).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.InsurerAccount).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.InsurerComment).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.BankShare).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.BankAccount).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.BankComment).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.TransactionCode).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestedInsurance).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.InsurerShare).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.MetaData).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion

        }
    }
}
