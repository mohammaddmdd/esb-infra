using BTM.Domain.AsyncRequests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class AsyncRequestConfiguration : IEntityTypeConfiguration<AsyncRequest>
    {
        public void Configure(EntityTypeBuilder<AsyncRequest> builder)
        {

            #region AsyncRequest

            builder
                .HasIndex(a => new { a.TrackerId })
                .HasName("IX_AsyncRequest_TrackerId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_AsyncRequest_RequestId")
                .IsUnique();

            builder
                .HasIndex(a => new { a.ClientId })
                .HasName("IX_AsyncRequest_ClientId");

            builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_AsyncRequest_ModuleApiId");

            builder
                .HasIndex(a => new { a.RegistrationDate })
                .HasName("IX_AsyncRequest_RegistrationDate");

            builder
                .HasIndex(a => new { a.CompleteDate })
                .HasName("IX_AsyncRequest_CompleteDate");

            builder.Property(p => p.TrackerId).HasMaxLength(450);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.ExecutorZone).HasColumnType("nvarchar(25)");

            #endregion

        }
    }
}
