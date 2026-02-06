using BTM.Domain.FinalizePublishPromissoryTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class FinalizePublishPromissoryTransactionConfiguration : IEntityTypeConfiguration<FinalizePublishPromissoryTransaction>
    {
        public void Configure(EntityTypeBuilder<FinalizePublishPromissoryTransaction> builder)
        {

            #region FinalizePublishPromissoryTransaction

            builder
               .HasIndex(a => new { a.TransactionId })
               .HasName("IX_FinalizePromissoryTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_FinalizePromissoryTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_FinalizePromissoryTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_FinalizePromissoryTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_FinalizePromissoryTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_FinalizePromissoryTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_FinalizePromissoryTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_FinalizePromissoryTransaction_RsCode");

            builder
              .HasIndex(a => new { a.SaftehRequestId })
              .HasName("IX_FinalizePromissoryTransaction_SaftehRequestId");

            builder
             .HasIndex(a => new { a.PromissoryId })
             .HasName("IX_FinalizePromissoryTransaction_PromissoryId");

            builder
           .HasIndex(a => new { a.PaymentId })
           .HasName("IX_FinalizePromissoryTransaction_PaymentId");

            builder.ToTable("FINALIZEPUBLISHPROMISSORYTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.SaftehRequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.ClientInfo).HasColumnType("NCLOB");
            builder.Property(p => p.PromissoryId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ErrorCode).HasColumnType("NCLOB");
            builder.Property(p => p.SignedPdf).HasColumnType("NCLOB");
            builder.Property(p => p.MultiSignedPdf).HasColumnType("NCLOB");


            #endregion
        }
    }
}
