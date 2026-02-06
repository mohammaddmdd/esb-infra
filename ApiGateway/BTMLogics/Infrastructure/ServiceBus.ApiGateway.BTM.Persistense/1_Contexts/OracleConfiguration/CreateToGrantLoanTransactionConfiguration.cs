using BTM.Domain.CreateToGrantLoanTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class CreateToGrantLoanTransactionConfiguration : IEntityTypeConfiguration<CreateToGrantLoanTransaction>
    {
        public void Configure(EntityTypeBuilder<CreateToGrantLoanTransaction> builder)
        {
            #region CreateToGrantLoanTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CreateToGrantLoanTransactions_TransactionId");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CreateToGrantLoanTransactions_TransactionType");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CreateToGrantLoanTransactions_IsSuccess");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CreateToGrantLoanTransactions_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CreateToGrantLoanTransactions_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CreateToGrantLoanTransactions_BaseDateTime");

            builder.ToTable("CREATETOGRANTLOANTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.LoanTypeCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.ManualId).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.GrantDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.MetaData).HasColumnType("NCLOB").IsUnicode();

            #endregion
        }
    }
}
