//using IBMProxy.EF.Core.Models;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace IBMProxy.EF.Core.OracleConfigs
//{
//	public class ProxyToCBConfiguration : IEntityTypeConfiguration<ProxyToCB>
//    {
//        public void Configure(EntityTypeBuilder<ProxyToCB> builder)
//        {
//            builder.ToTable("ProxyToCB");
//            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
//            builder.Property(p => p.ExpirationMessageDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
//            builder.Property(p => p.Id).HasColumnType("ID").HasMaxLength(50);
//            builder.Property(p => p.CorellationId).HasColumnType("VARCHAR2").HasMaxLength(50);
//            builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(800);
//            builder.Property(p => p.RetryCount).HasColumnType("INT").HasDefaultValue(0);
//            builder.Property(p => p.State).HasColumnType("INT").HasDefaultValue(0);
//        }
//    }

	
//}