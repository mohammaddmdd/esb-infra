using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ClientAccountConfiguration : IEntityTypeConfiguration<ClientAccount>
    {
        public void Configure(EntityTypeBuilder<ClientAccount> builder)
        {
            builder.HasIndex(a => a.AccountNo);
            builder.HasKey(p => p.Id).HasName("PK_dbo.ClientAccounts");
            builder.Property(p => p.AccountNo).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
        }
    }
}