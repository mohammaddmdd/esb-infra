using BTM.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration;

public class TransactionTrackerConfiguration : IEntityTypeConfiguration<TransactionTracker>
{
    public void Configure(EntityTypeBuilder<TransactionTracker> builder)
    {
        builder.HasKey(m => m.Id);

        builder
            .HasIndex(m => new { m.TransactionId })
            .HasDatabaseName("IX_TransactionTracker_TransactionId");

        builder.Property(m => m.TransactionId).HasMaxLength(450).IsRequired();
        builder.Property(m => m.RequesterNodeKey).HasMaxLength(150).IsRequired();
        builder.Property(m => m.UpdaterNodeKey).HasMaxLength(150).IsRequired();

        
        builder.Property(p => p.SenderNodeCreationDateTime).IsRequired();
        builder.Property(p => p.UpdaterStartedNodeTime).IsRequired();
        builder.Property(p => p.DbInsertDate).IsRequired().HasDefaultValueSql("SYSDATETIME()");
        builder.Property(p => p.AppInsertDate).IsRequired();
    }
}
