using BTM.Domain.AsyncRequests;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class AsyncRequestConfiguration : IEntityTypeConfiguration<AsyncRequest>
    {
        public void Configure(EntityTypeBuilder<AsyncRequest> builder)
        {

            #region AsyncRequest

            //builder
            //    .HasIndex(a => new { a.TrackerId })
            //    .HasDatabaseName("IX_AsyncRequest_TrackerId");

            builder
                .HasIndex(a => new { a.RequestId })
                .HasDatabaseName("IX_AsyncRequest_RequestId")
                .IsUnique();

            builder
                .HasIndex(a => new { a.ClientId })
                .HasDatabaseName("IX_AsyncRequest_ClientId");

            builder
                .HasIndex(a => new { a.ModuleApiId })
                .HasDatabaseName("IX_AsyncRequest_ModuleApiId");

            builder
                .HasIndex(a => new { a.RegistrationDate })
                .HasDatabaseName("IX_AsyncRequest_RegistrationDate");

            builder
                .HasIndex(a => new { a.CompleteDate })
                .HasDatabaseName("IX_AsyncRequest_CompleteDate");


            builder
                .HasIndex(a => new { a.State })
                .HasDatabaseName("IX_AsyncRequest_State");

            builder.ToTable("ASYNCREQUESTS");
            builder.Property(p => p.TrackerId).HasColumnType("VARCHAR2").HasMaxLength(450).IsUnicode();
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500).IsUnicode();
            builder.Property(p => p.TransactionIds).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.CallbackUrl).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode();
            builder.Property(p => p.ExecutorZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.AcceptableRsCodes).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode();
            builder.Property(p => p.AsyncQAddress).HasColumnType("VARCHAR2").HasMaxLength(2000).IsUnicode();
            builder.Property(p => p.RequestBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.ResponseBody).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.QueueRequest).HasColumnType("NCLOB").IsUnicode();
            builder.Property(p => p.RegistrationDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.LastTryTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.CompleteDate).HasColumnType("TIMESTAMP").HasMaxLength(6);

            #endregion

        }
    }
}
