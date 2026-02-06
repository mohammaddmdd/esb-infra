using BTM.Domain.PayFacilityTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class PayFacilityConfiguration : IEntityTypeConfiguration<PayFacilityTransaction>
    {
        public void Configure(EntityTypeBuilder<PayFacilityTransaction> builder)
        {
            builder
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PayFacilityTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_PayFacilityTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_PayFacilityTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_PayFacilityTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_PayFacilityTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_PayFacilityTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_PayFacilityTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_PayFacilityTransaction_RsCode");

            builder
               .HasIndex(a => new { a.UserId })
               .HasName("IX_PayFacilityTransaction_UserId");




            builder.ToTable("PAYFACILITYTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.UserId).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.BankAccount).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.FacilityType).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.ReferenceNumber).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Amount).HasColumnType("NUMBER(18,2)");
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CoreAccountNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.CoreAccountType).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.FileNumber).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.EffectiveDate).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Location).HasColumnType("VARCHAR2").HasMaxLength(100);
            builder.Property(p => p.SourceDepositNumber).HasColumnType("VARCHAR2").HasMaxLength(100);

        }
    }
}