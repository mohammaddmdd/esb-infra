using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class RequestEndPointConfiguration : IEntityTypeConfiguration<RequestEndPoint>
    {
        public void Configure(EntityTypeBuilder<RequestEndPoint> builder)
        {
            builder.Property(p => p.Name).HasMaxLength(500);
            builder.Property(p => p.Address).HasMaxLength(1000);
            builder.Property(p => p.ThumbPrint).HasMaxLength(500);
            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.IncludeCertificate).HasDefaultValue<bool>(false);
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.CertificatePassword).HasMaxLength(2000);
            builder.Property(p => p.CommunicationType);
            builder.Property(p => p.QueueUsername).IsRequired(false).HasMaxLength(200);
            builder.Property(p => p.QueuePassword).IsRequired(false).HasMaxLength(200);
            builder.Property(p => p.UpdateAt).HasColumnType("datetime").IsRequired();
        }
    }
}
