using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    
    public class TransformHeaderConfiguration : IEntityTypeConfiguration<TransformHeader>
    {
        public void Configure(EntityTypeBuilder<TransformHeader> builder)
        {
            builder.ToTable("TRANSFORMHEADER");
            builder.Property(p => p.IncomingName).HasColumnType("VARCHAR2").HasMaxLength(2000);
            builder.Property(p => p.HeaderType).HasDefaultValue<HeaderType>(HeaderType.Input).IsRequired();
        }
    }
}