using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class TransformHeaderConfiguration : IEntityTypeConfiguration<TransformHeader>
    {
        public void Configure(EntityTypeBuilder<TransformHeader> builder)
        {
            builder.ToTable(nameof(TransformHeader));
            builder.Property(p => p.HeaderType).HasDefaultValue<HeaderType>(HeaderType.Input).IsRequired();
            builder.Property(p => p.IncomingName).HasMaxLength(3999);
        }
    }
}