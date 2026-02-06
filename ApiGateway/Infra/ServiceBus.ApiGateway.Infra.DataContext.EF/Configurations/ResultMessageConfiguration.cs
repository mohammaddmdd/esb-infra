using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class ResultMessageConfiguration : IEntityTypeConfiguration<ResultMessage>
    {
        public void Configure(EntityTypeBuilder<ResultMessage> builder)
        {
            builder.Property(p => p.FaMessage).IsUnicode().HasMaxLength(4000).IsRequired();
            builder.Property(p => p.EnMessage).IsUnicode().HasMaxLength(4000).IsRequired();
            builder.Property(p => p.Title).IsUnicode().HasMaxLength(200).IsRequired();
            builder.HasIndex(m => m.Title)
              .HasDatabaseName("IX_ResultMessages_Title").IsUnique().IsClustered(false);

            builder.HasMany(p => p.ThirdPartyMsgMappings)
                .WithOne(p => p.ResultMessage)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
