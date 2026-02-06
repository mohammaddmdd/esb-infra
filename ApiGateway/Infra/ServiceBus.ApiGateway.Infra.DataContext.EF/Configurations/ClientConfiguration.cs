using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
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


            //builder.HasMany(s => s.Parents)
            //      .WithOne(c => c.Parent)
            //      .HasForeignKey(c => c.ParentId)
            //      .OnDelete(DeleteBehavior.Cascade);


            builder.Property(p => p.Name).HasMaxLength(100).IsRequired().IsUnicode();
            builder.Property(p => p.ApiKey).HasColumnType("varchar(50)").IsRequired().IsUnicode();
            builder.Property(p => p.PublicKey).HasColumnType("varchar(8000)");
            builder.Property(p => p.CIFAuthNickname).HasMaxLength(100).IsUnicode();
            builder.Property(p => p.CIFAuthPassword).HasMaxLength(100).IsUnicode();
            builder.Property(p => p.BasicAuthUsername).HasMaxLength(100).IsUnicode();
            builder.Property(p => p.BasicAuthPassword).HasMaxLength(100).IsUnicode();
            builder.Property(p => p.BasicAuthGateIndex).HasMaxLength(50).IsUnicode();
            builder.Property(p => p.BasicAuthGateType).HasMaxLength(50).IsUnicode();
            builder.Property(p => p.RedirectAddresses).HasMaxLength(1000).IsUnicode();
            builder.Property(p => p.SharedSecret).HasMaxLength(50).IsUnicode();
            builder.Property(p => p.MobileNumber).HasMaxLength(100).IsUnicode();
            builder.Property(p => p.ValidAccounts).HasMaxLength(500).IsUnicode();
            builder.Property(p => p.SSOClientId).HasMaxLength(100).IsUnicode();
            builder.Property(p => p.RegisterDate).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("CONVERT(DATETIME,'19000101')"); 
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired().HasDefaultValueSql("CONVERT(DATETIME, '19000101')");
            builder.Property(p => p.CreatedBy).HasDefaultValueSql("0"); 
            builder.Property(p => p.UpdatedBy).HasDefaultValueSql("0");
            builder.Property(p => p.Version).HasDefaultValueSql("0");
            builder.Property(p => p.CIFStaticPassword).HasMaxLength(100).IsUnicode();

        }
    }
}