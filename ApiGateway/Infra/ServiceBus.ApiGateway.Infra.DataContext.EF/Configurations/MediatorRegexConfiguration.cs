using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace ServiceBus.ApiGateway.Infra.DataContext.EF.Configurations
{
    class MediatorRegexConfiguration : IEntityTypeConfiguration<MediatorRegex>
    {
        public void Configure(EntityTypeBuilder<MediatorRegex> builder)
        {

            builder.ToTable("MediatorRegexes");

            builder.Property(p => p.RegexInput).HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ReplacePattern).HasMaxLength(200).IsUnicode();
            builder.Property(p => p.CreatedAt).HasColumnType("datetime").IsRequired();
            builder.Property(p => p.UpdatedAt).HasColumnType("datetime").IsRequired();
            builder.HasOne(p => p.Mediator).WithMany(t => t.MediatorRegexs).HasForeignKey("Mediator_Id");
            builder.HasOne(p => p.RegexRoll).WithMany(t => t.MediatorRegexs).HasForeignKey("RegexRoll_Id");
            builder.Property(p => p.LogPort).HasDefaultValueSql("0");
            builder.Property(p => p.IsActive).HasDefaultValue(true);
            //builder.Property("MediatorId").HasColumnName("Mediator_Id");
            //builder.Property(p=>p.RegexRoll).HasColumnName("RegexRoll_Id"); 


        }
    }
}
