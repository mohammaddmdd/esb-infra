using BTM.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class NotificationStoryConfiguration : IEntityTypeConfiguration<NotificationStory>
    {
        public void Configure(EntityTypeBuilder<NotificationStory> builder)
        {

            #region NotificationStory

            builder
                .HasIndex(a => new { a.NotifKind })
                .HasDatabaseName("IX_NotificationStory_NotifKind");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_NotificationStory_InsertDate");

            builder
                .HasIndex(a => new { a.RetryCount })
                .HasDatabaseName("IX_NotificationStory_RetryCount");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_NotificationStory_BaseDateTime");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_NotificationStory_RequestId");

            builder
                .HasIndex(a => new { a.ActivationDateTime })
                .HasDatabaseName("IX_NotificationStory_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");

            builder.ToTable("NOTIFICATIONSTORIES");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.RequestBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ResponseBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ActivationDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion

        }
    }
}
