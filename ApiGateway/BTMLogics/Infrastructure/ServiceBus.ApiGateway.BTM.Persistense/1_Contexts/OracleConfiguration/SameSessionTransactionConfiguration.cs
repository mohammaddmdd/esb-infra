//using BTM.Domain.SameSessions;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;

//namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
//{
//    public class SameSessionTransactionConfiguration : IEntityTypeConfiguration<SameSessionTransaction>
//    {
//        public void Configure(EntityTypeBuilder<SameSessionTransaction> builder)
//        {

//            #region GroupPaymentTransaction

//            builder.ToTable("SAMESESSIONTRANSACTIONS");

//            builder.Property(p => p.TransactionId).HasMaxLength(450).IsUnicode();
//            builder.Property(p => p.RequestId).HasMaxLength(500).IsUnicode();
//            builder.Property(p => p.SameSessionIndexes).HasMaxLength(500).IsUnicode();
//            builder.Property(p => p.DestinationZone).HasMaxLength(100).IsUnicode();
//            builder.Property(p => p.EndPointAddress).HasMaxLength(250).IsUnicode();
//            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
//            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
//            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
//            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

//            #endregion

//        }
//    }
//}
