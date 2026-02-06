using BTM.Domain.HearBeats;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
{
    public class HeartBeatConfiguration : IEntityTypeConfiguration<HeartBeat>
    {
        public void Configure(EntityTypeBuilder<HeartBeat> builder)
        {
            #region HeartBeat

            builder.Property(p => p.RowVersion).HasColumnType("TimeStamp").IsRowVersion();

            #endregion  
        }
    }
}
