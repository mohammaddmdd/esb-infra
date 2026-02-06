using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BTM.Domain.ChakadTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Chakad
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
             .HasDatabaseName("IX_ChakadChequeIssue_UserIdSayadId");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.SayadId).HasMaxLength(100);
            builder.Property(p => p.SerialNo).HasMaxLength(100);
            builder.Property(p => p.SeriesNo).HasMaxLength(100);
            builder.Property(p => p.FromIban).HasMaxLength(50);
            builder.Property(p => p.DueDate).HasMaxLength(50);
            builder.Property(p => p.Description).HasMaxLength(4000);
            builder.Property(p => p.ToIban).HasMaxLength(50);
            builder.Property(p => p.Reason).HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasMaxLength(100);
            builder.Property(p => p.UserRequestId).HasMaxLength(100);

            #endregion
        }
    }
}
