using BTM.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            #region Transaction

            builder
                .HasIndex(a => new { a.ModuleId })
                .HasDatabaseName("IX_Transaction_ModuleId")
                .HasFilter("[ModuleId] != 0")
                .HasFilter("[ModuleId] Is NOT NULL");

            builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasDatabaseName("IX_Transaction_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0")
                .HasFilter("[ModuleApiId] Is NOT NULL");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_Transaction_InsertDate");

            builder
                .HasIndex(a => new { a.UpdatedDateTime })
                .HasDatabaseName("IX_Transaction_UpdatedDateTime");

            builder
                .HasIndex(a => new { a.RequestDateTime })
                .HasDatabaseName("IX_Transaction_RequestDateTime");

            builder
                .HasIndex(a => new { a.EsbResponseRsCode })
                .HasDatabaseName("IX_Transaction_EsbResponseRsCode");

            builder
                .HasIndex(a => new { a.State })
                .HasDatabaseName("IX_Transaction_State");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_Transaction_RequestId");
            
            builder
                .HasIndex(a => new { a.TrackerId })
                .HasDatabaseName("IX_Transaction_TrackerId");

            builder.ToTable("TRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.TrackerId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.EsbRequestZone).HasColumnType("VARCHAR2").HasMaxLength(25).IsUnicode();
            builder.Property(p => p.EsbResponseTimes).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.ProxyResponseTimes).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.RequestUrl).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.RequestBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.TransactionKindStep).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.TransactionKindReversed).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ResponseBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RowVersion).HasColumnType("RAW").HasMaxLength(50);
            builder.Property(p => p.ReversedObject).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.PaymentTimeout).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.RequestDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.UpdatedDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);


            #endregion
        }
    }
}
