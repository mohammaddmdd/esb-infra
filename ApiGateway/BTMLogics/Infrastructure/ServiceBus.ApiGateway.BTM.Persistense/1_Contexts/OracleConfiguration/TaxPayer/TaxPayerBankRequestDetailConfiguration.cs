using Microsoft.EntityFrameworkCore.Metadata.Builders;
using BTM.Domain.TaxPayerTransactions;
using Microsoft.EntityFrameworkCore;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.TaxPayer
{
    public class TaxPayerBankRequestDetailConfiguration : IEntityTypeConfiguration<TaxPayerBankRequestDetail>
    {
        public void Configure(EntityTypeBuilder<TaxPayerBankRequestDetail> builder)
        {
            builder
              .HasOne(p => p.TaxPayerBankRequest)
              .WithMany(b => b.TaxPayerBankRequestDetails);

            builder
                .HasIndex(a => new { a.NationalId })
                .HasDatabaseName("IX_TaxPayerBankRequestDetail_NationalId");

            builder
                .HasIndex(a => new { a.NameFamily })
                .HasDatabaseName("IX_TaxPayerBankRequestDetail_NameFamily");

            builder
                .HasIndex(a => new { a.FromDate })
                .HasDatabaseName("IX_TaxPayerBankRequestDetail_FromDate");

            builder
                .HasIndex(a => new { a.ToDate })
                .HasDatabaseName("IX_TaxPayerBankRequestDetail_ToDate");

            builder.ToTable("TAXPAYERBANKREQUESTDETAIL");
            builder.Property(p => p.FromDate).HasColumnType("VARCHAR2").HasMaxLength(30);
            builder.Property(p => p.ToDate).HasColumnType("VARCHAR2").HasMaxLength(30);
            builder.Property(p => p.PersonType).HasColumnType("VARCHAR2").HasMaxLength(10);
            builder.Property(p => p.NameFamily).HasColumnType("VARCHAR2").HasMaxLength(250).IsUnicode();
            builder.Property(p => p.NationalId).HasColumnType("VARCHAR2").HasMaxLength(30);
        }
    }
}
