using BTM.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {

            #region Notification

            builder
                .HasIndex(a => new { a.NotifKind })
                .HasName("IX_Notification_NotifKind");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_Notification_InsertDate");

            builder
                .HasIndex(a => new { a.RetryCount })
                .HasName("IX_Notification_RetryCount");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_Notification_RequestId");

            builder
                .HasIndex(a => new { a.ActivationDateTime })
                .HasName("IX_Notification_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");


            builder.Property(p => p.Id).HasMaxLength(450);
            builder.Property(p => p.Body).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.DestinationZone).HasColumnType("nvarchar(25)");
            builder.HasKey(n => new { n.Id, n.NotifKind });
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);

            #endregion

        }
    }
}
