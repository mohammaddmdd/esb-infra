using BTM.Domain.GetFollowCdTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration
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

            builder.Property(p => p.TransactionId).HasMaxLength(450);
            builder.Property(p => p.Message).HasMaxLength(4000);
            builder.Property(p => p.RequestId).HasMaxLength(500);
            builder.Property(p => p.ErrorCode).HasMaxLength(300);
            builder.Property(p => p.ShahabCd).HasMaxLength(300);
            builder.Property(p => p.BankCode).HasMaxLength(300);
            builder.Property(p => p.AccountType).HasMaxLength(300);
            builder.Property(p => p.AccountNature).HasMaxLength(300);
            builder.Property(p => p.AccountState).HasMaxLength(300);
            builder.Property(p => p.DepositType).HasMaxLength(300);
            builder.Property(p => p.FollowCodeRequest).HasMaxLength(300);
            builder.Property(p => p.FollowCodeResponse).HasMaxLength(300);
            builder.Property(p => p.LegalId).HasMaxLength(300);
            builder.Property(p => p.NationalCd).HasMaxLength(300);
            builder.Property(p => p.OpenDate).HasMaxLength(300);
            builder.Property(p => p.ShebaId).HasMaxLength(300);
            builder.Property(p => p.EndPointAddress).HasMaxLength(250);
            builder.Property(p => p.DestinationZone).HasMaxLength(25);


            #endregion

        }
    }
}
