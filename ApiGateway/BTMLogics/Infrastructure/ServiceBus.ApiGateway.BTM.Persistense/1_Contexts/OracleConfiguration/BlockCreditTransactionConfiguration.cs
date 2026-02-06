using BTM.Domain.BlockCredit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class BlockCreditTransactionConfiguration : IEntityTypeConfiguration<BlockCreditTransaction>
    {
        public void Configure(EntityTypeBuilder<BlockCreditTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_BlockCreditTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_BlockCreditTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_BlockCreditTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_BlockCreditTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_BlockCreditTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_BlockCreditTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_BlockCreditTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_BlockCreditTransaction_RsCode");

            builder
              .HasIndex(a => new { a.HashCode })
              .HasName("IX_BlockCreditTransaction_HashCode");

            builder
                .HasIndex(a => new { a.BlockType })
                .HasName("IX_BlockCreditTransaction_BlockType");


            builder.ToTable("BLOCKCREDITTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)").IsRequired(false);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.HashCode).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.Wallet).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.PaymentTerminalType).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.GroupType).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.BlockType).HasColumnType("VARCHAR2").IsRequired(false).HasMaxLength(100);
        }
    }
}
