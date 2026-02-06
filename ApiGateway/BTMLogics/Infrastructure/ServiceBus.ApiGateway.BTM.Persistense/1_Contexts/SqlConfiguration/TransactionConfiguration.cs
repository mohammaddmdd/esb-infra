using BTM.Domain.Transactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {

            #region Transaction

           builder
                .HasIndex(a => new { a.ModuleId })
                .HasName("IX_Transaction_ModuleId")
                .HasFilter("[ModuleId] != 0")
                .HasFilter("[ModuleId] Is NOT NULL");

           builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_Transaction_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0")
                .HasFilter("[ModuleApiId] Is NOT NULL");

           builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_Transaction_InsertDate");

           builder
                .HasIndex(a => new { a.UpdatedDateTime })
                .HasName("IX_Transaction_UpdatedDateTime");

           builder
                .HasIndex(a => new { a.RequestDateTime })
                .HasName("IX_Transaction_RequestDateTime");

           builder
                .HasIndex(a => new { a.EsbResponseRsCode })
                .HasName("IX_Transaction_EsbResponseRsCode");

           builder
                .HasIndex(a => new { a.State })
                .HasName("IX_Transaction_State");

           builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_Transaction_RequestId"); 
            
            builder
                .HasIndex(a => new { a.TrackerId })
                .HasName("IX_Transaction_TrackerId");

           builder.Property(p => p.TransactionId).HasMaxLength(450);
           builder.Property(p => p.TrackerId).HasMaxLength(450);
           builder.Property(p => p.EsbResponseTimes).HasMaxLength(250);
           builder.Property(p => p.ProxyResponseTimes).HasMaxLength(250);
           builder.Property(p => p.RequestUrl).HasMaxLength(500);
           builder.Property(p => p.RequestBody).HasMaxLength(4000);
           builder.Property(p => p.TransactionKindStep).HasMaxLength(250);
           builder.Property(p => p.TransactionKindReversed).HasMaxLength(250);
           builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.RowVersion).HasColumnType("TimeStamp").IsRowVersion();
            builder.Property(p => p.EsbRequestZone).HasColumnType("nvarchar(25)");

            #endregion

        }
    }
}
