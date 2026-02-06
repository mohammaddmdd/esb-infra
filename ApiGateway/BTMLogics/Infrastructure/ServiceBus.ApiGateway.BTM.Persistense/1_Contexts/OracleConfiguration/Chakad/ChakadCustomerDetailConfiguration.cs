using BTM.Domain.ChakadTransactions;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Chakad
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

            builder.ToTable("CHAKADCUSTOMERDETAILS");
            builder.Property(p => p.IdCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.ShahabId).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.CustomerType).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.Name).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.ServiceName).HasColumnType("VARCHAR2").HasMaxLength(50).IsUnicode();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion
        }
    }
}
