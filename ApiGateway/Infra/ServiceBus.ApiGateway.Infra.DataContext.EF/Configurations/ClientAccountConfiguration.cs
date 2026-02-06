using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    public class ClientAccountConfiguration : IEntityTypeConfiguration<ClientAccount>
    {
        public void Configure(EntityTypeBuilder<ClientAccount> builder)
        {
            builder.HasIndex(a => a.AccountNo);
            builder.HasKey(p => p.Id).HasName("PK_dbo.ClientAccounts");

            builder.Property(p => p.AccountNo).HasColumnType("varchar(50)").IsRequired().IsUnicode();
        }
    }
}