using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    class ResultMessageConfiguration : IEntityTypeConfiguration<ResultMessage>
    {
        public void Configure(EntityTypeBuilder<ResultMessage> builder)
        {
            builder.Property(p => p.FaMessage).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(2000).IsRequired();
            builder.Property(p => p.EnMessage).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(2000).IsRequired();
            builder.Property(p => p.Title).HasColumnType("VARCHAR2").IsUnicode().HasMaxLength(200).IsRequired();
            builder.HasIndex(m => m.Title)
                .HasDatabaseName("IX_ResultMessages_Title").IsUnique().IsClustered(false);

            builder.HasMany(p => p.ThirdPartyMsgMappings)
                .WithOne(p => p.ResultMessage)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
