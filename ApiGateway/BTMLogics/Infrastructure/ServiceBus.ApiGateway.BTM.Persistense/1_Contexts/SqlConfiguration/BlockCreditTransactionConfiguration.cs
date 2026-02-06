using BTM.Domain.BlockCredit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class BlockCreditTransactionConfiguration : IEntityTypeConfiguration<BlockCreditTransaction>
    {
        public void Configure(EntityTypeBuilder<BlockCreditTransaction> builder)
        {
            #region BlockCredit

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


            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);
            builder.Property(p => p.ReferenceNumber).HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasMaxLength(50);
            builder.Property(p => p.Amount).IsRequired(false);
            builder.Property(p => p.InsertDate).HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasMaxLength(6).IsRequired();
            builder.Property(p => p.HashCode).HasMaxLength(500);
            builder.Property(p => p.Wallet).HasMaxLength(50);
            builder.Property(p => p.PaymentTerminalType).HasMaxLength(50);
            builder.Property(p => p.GroupType).HasMaxLength(50);
            builder.Property(p => p.BlockType).IsRequired(false).HasMaxLength(100);

            #endregion
        }
    }
}
