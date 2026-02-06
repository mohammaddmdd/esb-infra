using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class AMQueueConfiguration : IEntityTypeConfiguration<AMQueue>
    {
        public void Configure(EntityTypeBuilder<AMQueue> builder)
        {
            builder.Property(p => p.InBondQueueName).HasMaxLength(250).IsRequired().IsUnicode();
            builder.Property(p => p.OutBondQueueName).HasMaxLength(250).IsUnicode();
            builder.Property(p => p.CorrellationName).HasMaxLength(250).IsUnicode(); 
            builder.Property(p => p.InEndPointAddress).HasMaxLength(800).IsUnicode();
            builder.Property(p => p.OutEndPointAddress).HasMaxLength(800).IsUnicode();
            builder.Property(p => p.ConcurrentConsumerCount).IsRequired();
            builder.Property(p => p.Enabled).IsRequired();
            builder.Property(p => p.InUserName).HasMaxLength(250).IsUnicode();
            builder.Property(p => p.InPassword).HasMaxLength(250).IsUnicode();
            builder.Property(p => p.OutUserName).HasMaxLength(250).IsUnicode();
            builder.Property(p => p.OutPassword).HasMaxLength(250).IsUnicode();
            builder.Property(p => p.AcknowledgementMode).IsRequired();
            builder.Property(p => p.AcknowledgementStrategy).IsRequired();
            builder.Property(p => p.MaxIncomingRequestCheckingInterval).IsRequired();
            builder.Property(p => p.MsgDeliveryMode).IsRequired();
            builder.Property(p => p.MaxCount).IsRequired();
            builder.Property(p => p.MaxTime).IsRequired();

        }
    }
}
