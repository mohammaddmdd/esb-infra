using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Simulator.Shared.Models.EntityModels;

namespace Simulator.DbLayer.EF.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("User");
            builder.HasIndex(m => new { m.UserName }).IsUnique();
            builder.Property(m => m.FirstName).HasMaxLength(50).IsRequired();
            builder.Property(m => m.LastName).HasMaxLength(50).IsRequired();
            builder.Property(m => m.MobileNumber).HasMaxLength(50);
            builder.Property(m => m.Password).HasMaxLength(50).IsRequired();
            builder.Property(m => m.UserName).HasMaxLength(50).IsRequired();
            builder.Property(m => m.Description).HasMaxLength(4000);
            builder.Property(m => m.State).HasConversion<string>().HasMaxLength(50);
            builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(50);
            builder.Property(m => m.AreaId);//.IsRequired();

            builder.HasMany(m => m.Conditions).WithOne(s => s.User).HasForeignKey(a => a.UserId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            builder.HasMany(m => m.Scenarios).WithOne(s => s.User).HasForeignKey(a => a.UserId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            builder.HasMany(m => m.ModuleApis).WithOne(s => s.User).HasForeignKey(a => a.UserId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
            builder.HasMany(m => m.Modules).WithOne(s => s.User).HasForeignKey(a => a.UserId).IsRequired().OnDelete(DeleteBehavior.ClientNoAction);
        }
    }
}