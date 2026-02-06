using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class AMQueueConfiguration : IEntityTypeConfiguration<AMQueue>
    {
        public void Configure(EntityTypeBuilder<AMQueue> builder)
        {
            builder.Property(p => p.InBondQueueName).HasColumnType("VARCHAR2").HasMaxLength(250).IsRequired().IsUnicode();
            builder.Property(p => p.OutBondQueueName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.CorrellationName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode(); 
            builder.Property(p => p.InEndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(800).IsUnicode();
            builder.Property(p => p.OutEndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(800).IsUnicode();
            builder.Property(p => p.ConcurrentConsumerCount).IsRequired();
            builder.Property(p => p.Enabled).IsRequired();
            builder.Property(p => p.Id).HasColumnType("VARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.InUserName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.InPassword).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.OutUserName).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.OutPassword).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.AcknowledgementMode).IsRequired();
            builder.Property(p => p.AcknowledgementStrategy).IsRequired();
            builder.Property(p => p.MaxIncomingRequestCheckingInterval).IsRequired();
            builder.Property(p => p.MsgDeliveryMode).IsRequired();
            builder.Property(p => p.MaxCount).IsRequired();
            builder.Property(p => p.MaxTime).IsRequired();
            builder.Property(p => p.LastModifiedDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.ExecutorZone).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();

        }
    }
}
