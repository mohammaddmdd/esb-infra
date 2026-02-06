using BTM.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {

            #region Notification

            builder
                .HasIndex(a => new { a.NotifKind })
                .HasDatabaseName("IX_Notification_NotifKind");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_Notification_InsertDate");

            builder
                .HasIndex(a => new { a.RetryCount })
                .HasDatabaseName("IX_Notification_RetryCount");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_Notification_RequestId");

            builder
                .HasIndex(a => new { a.ActivationDateTime })
                .HasDatabaseName("IX_Notification_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");

            builder.ToTable("NOTIFICATIONS");
            builder.HasKey(a => new { a.Id, a.NotifKind });
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(450).IsUnicode();
            builder.Property(p => p.Body).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ActivationDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.ExpirationMessageDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);

            #endregion

        }
    }
}
