using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.OracleConfiguration
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.HasIndex(a => a.ApiKey).IsUnique();
            builder.HasIndex(a => a.Enabled);

            builder.HasMany(s => s.ClientIps)
                .WithOne(c => c.Client)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.Subscriptions)
                    .WithOne(c => c.Client)
                    .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.StaticValues)
                    .WithOne(c => c.Client)
                    .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.ClientAccounts)
                    .WithOne(c => c.Client)
                    .OnDelete(DeleteBehavior.NoAction);

            builder.HasMany(s => s.Childs)
                  .WithOne(c => c.Child)
                  .HasForeignKey(c => c.ChildId)
                  .OnDelete(DeleteBehavior.Cascade);

            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(p => p.ApiKey).HasColumnType("VARCHAR2").HasMaxLength(50).IsRequired().IsUnicode();
            builder.Property(p => p.PublicKey).HasColumnType("CLOB").HasMaxLength(8000);
            builder.Property(p => p.CIFAuthNickname).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.CIFAuthPassword).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.BasicAuthUsername).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.BasicAuthPassword).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.BasicAuthGateIndex).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.BasicAuthGateType).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.RedirectAddresses).HasColumnType("VARCHAR2").HasMaxLength(1000).IsUnicode();
            builder.Property(p => p.SharedSecret).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.MobileNumber).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.ValidAccounts).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SSOClientId).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.RegisterDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.UpdatedAt).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired().HasDefaultValueSql("LOCALTIMESTAMP");
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
            builder.Property(p => p.CIFStaticPassword).HasColumnType("VARCHAR2").HasMaxLength(100).IsUnicode();
            builder.Property(p => p.CryptographyResponsePublicKey).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.OrganizationCode).HasColumnType("NCLOB").IsUnicode();

            //OraclePropertyBuilderExtensions.UseIdentityColumn(builder.Property(s => s.Id), 6000, 1);
            //builder.Property(p => p.Id).HasDefaultValueSql(default);
        }
    }
}