using BTM.Domain.HearBeats;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class HeartBeatConfiguration : IEntityTypeConfiguration<HeartBeat>
    {
        public void Configure(EntityTypeBuilder<HeartBeat> builder)
        {
            #region HeartBeat

            builder.ToTable("HEARTBEATS");
            //builder.Property(p => p.RowVersion).HasColumnType("TimeStamp").IsRowVersion();
            builder.Property(p => p.RowVersion).HasColumnType("RAW").HasMaxLength(50);
            builder.Property(p => p.LastHearBeat).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.NodeId).HasColumnType("VARCHAR2").HasMaxLength(2000);

            #endregion  
        }
    }
}
