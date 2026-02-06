using Core.Paya.DataCaptureService.DataContext.Entitys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServiceBus.ApiGateway.Core.Business.Entities;
using System;

namespace Core.Paya.DataCaptureService.DataContext.Configurations
{
    public class DataCaptureTestConfiguration : IEntityTypeConfiguration<DataCaptureTest>
    {
        public void Configure(EntityTypeBuilder<DataCaptureTest> builder)
        {
            builder.Property(p => p.Id).HasColumnType("NVARCHAR2").HasMaxLength(40).HasConversion(v => v.ToString().ToUpper(), v => Guid.Parse(v.ToUpper()));
            builder.Property(p => p.FileName).HasMaxLength(250).IsRequired().IsUnicode();
        }
    }
}
