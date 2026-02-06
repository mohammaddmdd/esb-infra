using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using BTM.Domain.ChakadTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Chakad
{
    public class ChakadCustomerDetailConfiguration : IEntityTypeConfiguration<ChakadCustomerDetail>
    {
        public void Configure(EntityTypeBuilder<ChakadCustomerDetail> builder)
        {
            #region ChakadCustomerDetail

            builder
                .HasIndex(a => new { a.IdCode })
                .HasDatabaseName("IX_ChakadCustomerDetail_IdCode");

            builder
                .HasIndex(a => new { a.IdType })
                .HasDatabaseName("IX_ChakadCustomerDetail_IdType");
           
            builder
                .HasIndex(a => new { a.ShahabId })
                .HasDatabaseName("IX_ChakadCustomerDetail_ShahabId");

            builder
                .HasIndex(a => new { a.CustomerType })
                .HasDatabaseName("IX_ChakadCustomerDetail_CustomerType");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_ChakadCustomerDetail_BaseDateTime");

            builder
              .HasIndex(a => new { a.ServiceName })
              .HasDatabaseName("IX_ChakadCustomerDetail_ServiceName");

            builder.Property(p => p.IdCode).HasMaxLength(50);
            builder.Property(p => p.ShahabId).HasMaxLength(50);
            builder.Property(p => p.CustomerType).HasMaxLength(50);         
            builder.Property(p => p.ServiceName).HasMaxLength(50);         

            #endregion
        }
    }
}
