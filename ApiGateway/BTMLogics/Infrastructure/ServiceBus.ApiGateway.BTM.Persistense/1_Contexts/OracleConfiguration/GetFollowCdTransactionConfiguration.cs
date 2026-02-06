using BTM.Domain.GetFollowCdTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration
{
    public class GetFollowCdTransactionConfiguration : IEntityTypeConfiguration<GetFollowCdTransaction>
    {
        public void Configure(EntityTypeBuilder<GetFollowCdTransaction> builder)
        {

            #region GetFollowCdTransaction
            builder
               .HasIndex(a => new { a.TransactionId })
               .HasName("IX_GetFollowCdTransaction_TransactionId");

            builder
               .HasIndex(a => new { a.IsSuccess })
               .HasName("IX_GetFollowCdTransaction_IsSuccess");

            builder
               .HasIndex(a => new { a.CreateDateTime })
               .HasName("IX_GetFollowCdTransaction_CreateDateTime");

            builder
               .HasIndex(a => new { a.InsertDate })
               .HasName("IX_GetFollowCdTransaction_InsertDate");

            builder
               .HasIndex(a => new { a.RequestId })
               .HasName("IX_GetFollowCdTransaction_RequestId");

            builder
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_GetFollowCdTransaction_BaseDateTime");

            builder
               .HasIndex(a => new { a.TransactionType })
               .HasName("IX_GetFollowCdTransaction_TransactionType");

            builder
               .HasIndex(a => new { a.RsCode })
               .HasName("IX_GetFollowCdTransaction_RsCode");


            builder.ToTable("GETFOLLOWCDTRANSACTIONS");
            builder.Property(p => p.TransactionId).HasColumnType("VARCHAR2").HasMaxLength(450);
            builder.Property(p => p.Message).HasColumnType("NCLOB");
            builder.Property(p => p.RequestId).HasColumnType("VARCHAR2").HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.ShahabCd).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.BankCode).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.AccountType).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.AccountNature).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.AccountState).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.DepositType).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.FollowCodeRequest).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.FollowCodeResponse).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.LegalId).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.NationalCd).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.OpenDate).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.ShebaId).HasColumnType("VARCHAR2").HasMaxLength(300);
            builder.Property(p => p.EndPointAddress).HasColumnType("VARCHAR2").HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasColumnType("VARCHAR2").HasMaxLength(25);
            builder.Property(p => p.InsertDate).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();
            builder.Property(p => p.BaseDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6);
            builder.Property(p => p.CreateDateTime).HasColumnType("TIMESTAMP").HasMaxLength(6).IsRequired();


            #endregion

        }
    }
}
