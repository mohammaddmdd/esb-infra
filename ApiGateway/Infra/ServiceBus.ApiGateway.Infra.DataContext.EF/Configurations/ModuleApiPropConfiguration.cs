using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ModuleApiPropConfiguration : IEntityTypeConfiguration<ModuleApiProp>
    {
        public void Configure(EntityTypeBuilder<ModuleApiProp> builder)
        {

            builder.Property(p => p.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
            builder.Property(p => p.Name).HasMaxLength(250).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(500);
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("GETDATE()");
            builder.HasOne(p => p.ModuleApi).WithMany(p => p.ModuleApiProps);
            builder.Property(p => p.CreatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).IsRequired().HasDefaultValueSql("0");
            builder.Property(p => p.Version).IsRequired().HasDefaultValueSql("1");
            builder.Property(p => p.DefaultValue).HasMaxLength(250);



        }
    }
}
