using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
    {
        public void Configure(EntityTypeBuilder<InvoiceItem> builder)
        {


            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.FromDate).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.ToDate).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.CreatedBy).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.UpdatedBy).HasDefaultValue("0").IsRequired();
            builder.Property(p => p.Version).HasDefaultValue("0").IsRequired();
            builder.HasKey(p => p.Id); 
        }
    }
}
