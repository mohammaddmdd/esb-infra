using BTM.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class NotificationStoryConfiguration : IEntityTypeConfiguration<NotificationStory>
    {
        public void Configure(EntityTypeBuilder<NotificationStory> builder)
        {

            #region NotificationStory

            builder
                .HasIndex(a => new { a.NotifKind })
                .HasName("IX_NotificationStory_NotifKind");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_NotificationStory_InsertDate");

            builder
                .HasIndex(a => new { a.RetryCount })
                .HasName("IX_NotificationStory_RetryCount");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_NotificationStory_BaseDateTime");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_NotificationStory_RequestId");

            builder
                .HasIndex(a => new { a.ActivationDateTime })
                .HasName("IX_NotificationStory_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.RequestBody).HasMaxLength(4000);
            builder.Property(p => p.RequestBody).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.DestinationZone).HasColumnType("nvarchar(25)");

            #endregion

        }
    }
}
