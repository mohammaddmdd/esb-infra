using BTM.Domain.ChakadTransactions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;


namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Chakad
{
    public class ChakadChequeIssueConfiguration : IEntityTypeConfiguration<ChakadChequeIssueTransaction>
    {
        public void Configure(EntityTypeBuilder<ChakadChequeIssueTransaction> builder)
        {
            #region ChakadActivationTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ChakadChequeIssue_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_ChakadChequeIssue_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasDatabaseName("IX_ChakadChequeIssue_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_ChakadChequeIssue_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_ChakadChequeIssue_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_ChakadChequeIssue_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_ChakadChequeIssue_TransactionType");

            builder
                .HasIndex(a => new { a.RsCode })
                .HasDatabaseName("IX_ChakadChequeIssue_RsCode");

            builder
             .HasIndex(a => new { a.SayadId })
             .HasDatabaseName("IX_ChakadChequeIssue_SayadId");

            builder
                .HasIndex(a => new { a.FromIban })
                .HasDatabaseName("IX_ChakadChequeIssue_FromIban");

            builder
             .HasIndex(a => new { a.ToIban })
             .HasDatabaseName("IX_ChakadChequeIssue_ToIban");

            builder
            .HasIndex(a => new { a.UserRequestId , a.SayadId })
            .HasDatabaseName("IX_ChakadChequeIssue_URIdSayad");

            builder.ToTable("CHAKADCHEQUEISSUETRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.SayadId).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SerialNo).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SeriesNo).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.FromIban).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.DueDate).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Description).HasColumnType("VARCHAR2").HasMaxLength(4000).IsUnicode();
            builder.Property(p => p.ToIban).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Reason).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.UserRequestId).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();

            #endregion
        }
    }
}
