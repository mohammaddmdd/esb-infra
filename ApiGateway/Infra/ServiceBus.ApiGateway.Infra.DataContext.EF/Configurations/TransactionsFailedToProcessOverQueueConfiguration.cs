using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class TransactionsFailedToProcessOverQueueConfiguration : IEntityTypeConfiguration<TransactionsFailedToProcessOverQueue>
    {
        public void Configure(EntityTypeBuilder<TransactionsFailedToProcessOverQueue> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.TransactionsFailedToProcessOverQueues");
            builder.HasIndex(p => p.RequestId).HasDatabaseName("IX_TransactionsFailedToProcess_RequestId").IsUnique(false);
            builder.HasIndex(p => p.CorrelationId).HasDatabaseName("IX_TransactionsFailedToProcess_CorrelationId").IsUnique(false);
            builder.HasIndex(p => p.TransactionId).HasDatabaseName("IX_TransactionsFailedToProcess_TransactionId").IsUnique(false);
            builder.HasIndex(p => p.ExecuterZone).HasDatabaseName("IX_TransactionsFailedToProcess_ExecuterZone").IsUnique(false);
            builder.HasIndex(p => p.InsertDate).HasDatabaseName("IX_TransactionsFailedToProcess_InsertDate").IsUnique(false);

            builder.Property(p => p.RequestId).HasMaxLength(255);
            builder.Property(p => p.CorrelationId).HasMaxLength(500);
            builder.Property(p => p.TransactionId).HasMaxLength(255);
            builder.Property(p => p.TransactionKinds).HasMaxLength(500);
            builder.Property(p => p.ExecuterZone).HasMaxLength(255);
        }
    }
}
