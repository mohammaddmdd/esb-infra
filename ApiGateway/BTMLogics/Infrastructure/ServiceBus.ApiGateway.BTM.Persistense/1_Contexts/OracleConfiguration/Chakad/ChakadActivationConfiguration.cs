using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using BTM.Domain.ChakadTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Chakad
{
    public class ChakadActivationConfiguration : IEntityTypeConfiguration<ChakadActivationTransaction>
    {
        public void Configure(EntityTypeBuilder<ChakadActivationTransaction> builder)
        {
            #region ChakadActivationTransaction

            builder
                .HasIndex(a => new { a.TransactionId })
                .HasDatabaseName("IX_ChakadActivation_TransactionId");

            builder
                .HasIndex(a => new { a.IsSuccess })
                .HasDatabaseName("IX_ChakadActivation_IsSuccess");

            builder
                .HasIndex(a => new { a.CreateDateTime })
                .HasDatabaseName("IX_ChakadActivation_CreateDateTime");

            builder
                .HasIndex(a => new { a.InsertDate })
                .HasDatabaseName("IX_ChakadActivation_InsertDate");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_ChakadActivation_RequestId");

            builder
                .HasIndex(a => new { a.BaseDateTime })
                .HasDatabaseName("IX_ChakadActivation_BaseDateTime");

            builder
                .HasIndex(a => new { a.TransactionType })
                .HasDatabaseName("IX_ChakadActivation_TransactionType");

            builder
                .HasIndex(a => new { a.RsCode })
                .HasDatabaseName("IX_ChakadActivation_RsCode");

            builder
             .HasIndex(a => new { a.MobileNumber })
             .HasDatabaseName("IX_ChakadActivation_MobileNumber");

            builder
                .HasIndex(a => new { a.IdCode })
                .HasDatabaseName("IX_ChakadActivation_IdCode");

            builder
                .HasIndex(a => new { a.IdType })
                .HasDatabaseName("IX_ChakadActivation_IdType");

            builder
                .HasIndex(a => new { a.ShahabId })
                .HasDatabaseName("IX_ChakadActivation_ShahabId");

            builder.ToTable("CHAKADACTIVATIONTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.MobileNumber).HasColumnType("VARCHAR2").HasMaxLength(20);
            builder.Property(p => p.ActivationTicketId).HasColumnType("VARCHAR2").HasMaxLength(1000);
            builder.Property(p => p.ChallengeCode).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.IdCode).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.ShahabId).HasColumnType("VARCHAR2").HasMaxLength(50);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();

            #endregion
        }
    }   
}
