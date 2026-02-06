using BTM.Domain.TransactionIds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class TransactionIdConfiguration : IEntityTypeConfiguration<TransactionId>
    {
        public void Configure(EntityTypeBuilder<TransactionId> builder)
        {
            #region TransactionId

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_TransactionId_InsertDate");

            builder.Property(p => p.Id).HasMaxLength(450);

            #endregion

        }
    }
}
