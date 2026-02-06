using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BTM.Domain.RejectSettlementTransaction;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class RejectSettlementTransactionConfiguration : IEntityTypeConfiguration<RejectSettlementTransaction>
    {
        public void Configure(EntityTypeBuilder<RejectSettlementTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_RejectSettlementTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_RejectSettlementTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_RejectSettlementTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_RejectSettlementTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_RejectSettlementTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_RejectSettlementTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_RejectSettlementTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_RejectSettlementTransaction_RsCode");

            builder
              .HasIndex(a => new { a.OriginalTransactionId })
              .HasName("IX_RejectSettlementTransaction_OriginalTransactionId");



            builder.ToTable("REJECTSETTLEMENTTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.OriginalTransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.SettlementId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50);

        }
    }
}
