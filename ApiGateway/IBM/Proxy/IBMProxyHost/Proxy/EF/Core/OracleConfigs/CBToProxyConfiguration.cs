using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using IBMProxy.EF.Core.Models;

namespace IBMProxy.EF.Core.OracleConfigs
{
	//public class CBToProxyConfiguration : IEntityTypeConfiguration<CBToProxy>
	//{
	//	public void Configure(EntityTypeBuilder<CBToProxy> builder)
	//	{
	//		builder.ToTable("CBTOPROXY");
	//		builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6);
	//		builder.Property(p => p.Id).HasColumnType("ID").HasMaxLength(50);
	//		builder.Property(p => p.CorellationId).HasColumnType("VARCHAR2").HasMaxLength(50);
	//		builder.Property(p => p.Message).HasColumnType("VARCHAR2").HasMaxLength(800);

	//	}
	//}
}
