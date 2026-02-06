using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class BankConfiguration : IEntityTypeConfiguration<Bank>
    {
        public void Configure(EntityTypeBuilder<Bank> builder)
        {
            builder.HasKey(p => p.Id).HasName("PK_dbo.Banks"); 
            builder.Property(p => p.Name).HasMaxLength(100).IsRequired();
            builder.Property(p => p.Title).HasMaxLength(100).IsRequired();

            builder.HasMany(s => s.ModuleApiInputTypes)
                .WithOne(c => c.Bank).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
