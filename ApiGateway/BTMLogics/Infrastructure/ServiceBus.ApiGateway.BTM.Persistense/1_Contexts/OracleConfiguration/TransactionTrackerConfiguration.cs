using BTM.Domain.Transactions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration;

public class TransactionTrackerConfiguration : IEntityTypeConfiguration<TransactionTracker>
{
    public void Configure(EntityTypeBuilder<TransactionTracker> builder)
    {
        builder.ToTable("TRANSACTION_TRACKER");

        builder.HasKey(m => m.Id);

        builder
            .HasIndex(m => new { m.TransactionId })
            .HasDatabaseName("IX_TransactionTracker_TransactionId");

        builder.Property(m => m.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450).IsRequired();
        builder.Property(m => m.RequesterNodeKey).HasColumnType("VARCHAR2").HasMaxLength(150).IsRequired();
        builder.Property(m => m.UpdaterNodeKey).HasColumnType("VARCHAR2").HasMaxLength(150).IsRequired();
        builder.Property(p => p.SenderNodeCreationDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
        builder.Property(p => p.UpdaterStartedNodeTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
        builder.Property(p => p.DbInsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("SYSTIMESTAMP");
        builder.Property(p => p.AppInsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
    }
}