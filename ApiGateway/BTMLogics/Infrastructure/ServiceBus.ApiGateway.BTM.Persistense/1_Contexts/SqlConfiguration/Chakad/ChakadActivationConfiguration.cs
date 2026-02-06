using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BTM.Domain.ChakadTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Chakad
{
    public class ChakadActivationTransactionConfiguration : IEntityTypeConfiguration<ChakadActivationTransaction>
    {
        public void Configure(EntityTypeBuilder<ChakadActivationTransaction> builder)
        {
            #region ChakadActivationTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ChakadActivation_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_ChakadActivation_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasDatabaseName("IX_ChakadActivation_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_ChakadActivation_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_ChakadActivation_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_ChakadActivation_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_ChakadActivation_TransactionType");

            builder
                .HasIndex(a => new { a.RsCode })
                .HasDatabaseName("IX_ChakadActivation_RsCode");          

            builder
             .HasIndex(a => new { a.MobileNumber })
             .HasDatabaseName("IX_ChakadActivation_MobileNumber");

            builder
               .HasIndex(a => new { a.IdCode })
               .HasDatabaseName("IX_ChakadActivation_IdCode");

            builder
                .HasIndex(a => new { a.IdType })
                .HasDatabaseName("IX_ChakadActivation_IdType");

            builder
                .HasIndex(a => new { a.ShahabId })
                .HasDatabaseName("IX_ChakadActivation_ShahabId");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.MobileNumber).HasMaxLength(20);
            builder.Property(p => p.ActivationTicketId).HasMaxLength(1000);
            builder.Property(p => p.ChallengeCode).HasMaxLength(500);
            builder.Property(p => p.IdCode).HasMaxLength(50);
            builder.Property(p => p.ShahabId).HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasMaxLength(500);

            #endregion
        }
    }
}
