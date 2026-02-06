using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.BTM.Models;
using System;

namespace ServiceBus.ApiGateway.BTM.Data
{
    public class TransactionsContext : DbContext
    {
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<IssueTransaction> IssueTransaction { get; set; }
        public DbSet<ArdTransaction> ArdTransactions { get; set; }
        public DbSet<ArdTransactionItem> ArdTransactionItems { get; set; }
        public DbSet<ReverseJobInfo> ReverseJobInfos { get; set; }
        public DbSet<BillChargeTransaction> BillChargeTransactions { get; set; }
        public DbSet<ChargingTransaction> ChargingTransactions { get; set; }
        public DbSet<AssuranceTransaction> AssuranceTransactions { get; set; }
        public DbSet<ArdPaymentInvoice> ArdPaymentInvoices { get; set; }
        public DbSet<ArdPaymentInvoiceItem> ArdPaymentInvoiceItems { get; set; }
        public DbSet<PayaTransaction> PayaTransactions { get; set; }
        public DbSet<TopUpTransaction> TopUpTransactions { get; set; }
        public DbSet<InstallmentPaymentTransaction> InstallmentPaymentTransactions { get; set; }
        public DbSet<SatnaTransaction> SatnaTransactions { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationStory> NotificationStories { get; set; }
        public DbSet<ChequeWithrawTransaction> ChequeWithrawTransactions { get; set; }
        public DbSet<AssuranceEditTransaction> AssuranceEditTransactions { get; set; }
        public DbSet<ProxyReverseTransaction> ProxyReverseTransactions { get; set; }
        public DbSet<TransferCardTransaction> TransferCardTransactions { get; set; }
        public DbSet<IssueSecondaryCard> IssueSecondaryCardTransactions { get; set; }
        public DbSet<TransactionId> TransactionIds { get; set; }
        public DbSet<FailedReverseJobInfo> FailedReverseJobInfos { get; set; }
        public DbSet<IssueTransactionDetail> IssueTransactionDetails { get; set; }
        public DbSet<DepositStateChangesTransaction> DepositStateChangesTransaction { get; set; }
        public DbSet<ReceivePodInstallmentTransaction> ReceivePodInstallmentTransactions { get; set; }
        public DbSet<DirectChargingTransaction> DirectChargingTransactions { get; set; }
        public DbSet<CyberCardTransaction> CyberCardTransaction { get; set; }
        public DbSet<AsyncRequest> AsyncRequests { get; set; }
        public DbSet<BcpTopupTransaction> BcpTopupTransactions { get; set; }
        public DbSet<CharityPaymentTransaction> CharityPaymentTransactions { get; set; }
        public DbSet<PinChargePurchaseTransaction> PinChargePurchaseTransactions { get; set; }
        public DbSet<PinChargeVoucher> PinChargeVouchers { get; set; }
        public DbSet<SatnaB2CTransaction> SatnaB2CTransactions { get; set; }
        public DbSet<PolPaymentOrderTransaction> PolPaymentOrderTransactions { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
               .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
               .AddJsonFile("appsettings.json")
               .Build();

            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                   .UseLazyLoadingProxies(true);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("Transaction");

            #region Transaction

            modelBuilder.Entity<Transaction>()
                .HasIndex(a => new { a.ModuleId })
                .HasName("IX_Transaction_ModuleId")
                .HasFilter("[ModuleId] != 0")
                .HasFilter("[ModuleId] Is NOT NULL");

            modelBuilder.Entity<Transaction>()
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_Transaction_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0")
                .HasFilter("[ModuleApiId] Is NOT NULL");

            modelBuilder.Entity<Transaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_Transaction_InsertDate");

            modelBuilder.Entity<Transaction>()
                .HasIndex(a => new { a.UpdatedDateTime })
                .HasName("IX_Transaction_UpdatedDateTime");

            modelBuilder.Entity<Transaction>()
                .HasIndex(a => new { a.RequestDateTime })
                .HasName("IX_Transaction_RequestDateTime");

            modelBuilder.Entity<Transaction>()
                .HasIndex(a => new { a.EsbResponseRsCode })
                .HasName("IX_Transaction_EsbResponseRsCode");

            modelBuilder.Entity<Transaction>()
                .HasIndex(a => new { a.State })
                .HasName("IX_Transaction_State");

            modelBuilder.Entity<Transaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_Transaction_RequestId");

            modelBuilder.Entity<Transaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<Transaction>().Property(p => p.EsbRequestZone).HasMaxLength(20);
            modelBuilder.Entity<Transaction>().Property(p => p.EsbResponseTimes).HasMaxLength(250);
            modelBuilder.Entity<Transaction>().Property(p => p.ProxyResponseTimes).HasMaxLength(250);
            modelBuilder.Entity<Transaction>().Property(p => p.RequestUrl).HasMaxLength(500);
            modelBuilder.Entity<Transaction>().Property(p => p.RequestBody).HasMaxLength(4000);
            modelBuilder.Entity<Transaction>().Property(p => p.TransactionKindStep).HasMaxLength(250);
            modelBuilder.Entity<Transaction>().Property(p => p.TransactionKindReversed).HasMaxLength(250);
            modelBuilder.Entity<Transaction>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region ArdTransaction

            modelBuilder.Entity<ArdTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ArdTransaction_TransactionId");

            modelBuilder.Entity<ArdTransaction>()
                .HasIndex(a => new { a.TokenId })
                .HasName("IX_ArdTransaction_TokenId");

            modelBuilder.Entity<ArdTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ArdTransaction_InsertDate");

            modelBuilder.Entity<ArdTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ArdTransaction_IsSuccess");

            modelBuilder.Entity<ArdTransaction>()
                .HasIndex(a => new { a.State })
                .HasName("IX_ArdTransaction_State");

            modelBuilder.Entity<ArdTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_ArdTransaction_TransactionType");

            modelBuilder.Entity<ArdTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ArdTransaction_RequestId");

            modelBuilder.Entity<ArdTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ArdTransaction_BaseDateTime");

            modelBuilder.Entity<ArdTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.SourceAccountNumber).HasMaxLength(50);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.DocNumber).HasMaxLength(500);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.PaymentId).HasMaxLength(500);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.SecondPaymentId).HasMaxLength(500);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.DestinationTransferInfoList).HasMaxLength(4000);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.EscrowAccountNumber).HasMaxLength(50);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.SecondDocNumber).HasMaxLength(500);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.BillSerialNumber).HasMaxLength(500);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.SecondaryBillSerialNumber).HasMaxLength(500);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.TokenId).HasMaxLength(450);
            modelBuilder.Entity<ArdTransaction>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region ArdPaymentInvoice

            modelBuilder.Entity<ArdPaymentInvoice>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ArdPaymentInvoice_TransactionId");

            modelBuilder.Entity<ArdPaymentInvoice>()
                .HasIndex(a => new { a.TokenId })
                .HasName("IX_ArdPaymentInvoice_TokenId");

            modelBuilder.Entity<ArdPaymentInvoice>()
                .HasIndex(a => new { a.TransferState })
                .HasName("IX_ArdPaymentInvoice_TransferState");

            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.ClientTimeStamp).HasMaxLength(50);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.RedirectAddress).HasMaxLength(500);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.SrcAccNo).HasMaxLength(50);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.DestAccList).HasMaxLength(4000);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.EscrowAccNo).HasMaxLength(50);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.PaymentId).HasMaxLength(500);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.SecondPaymentId).HasMaxLength(500);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.BranchUserName).HasMaxLength(50);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.DocNumber).HasMaxLength(500);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.SecondDocNumber).HasMaxLength(500);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.TokenId).HasMaxLength(450);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.SourceComment).HasMaxLength(1000);
            modelBuilder.Entity<ArdPaymentInvoice>().Property(p => p.EscrowComment).HasMaxLength(1000);

            #endregion

            #region IssueTransaction

            modelBuilder.Entity<IssueTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_IssueTransaction_TransactionId");

            modelBuilder.Entity<IssueTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_IssueTransaction_InsertDate");

            modelBuilder.Entity<IssueTransaction>()
                .HasIndex(a => new { a.BillSerialNumber })
                .HasName("IX_IssueTransaction_BillSerialNumber");

            modelBuilder.Entity<IssueTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_IssueTransaction_TransactionType");

            modelBuilder.Entity<IssueTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_IssueTransaction_IsSuccess");

            modelBuilder.Entity<IssueTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_IssueTransaction_RequestId");

            modelBuilder.Entity<IssueTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_IssueTransaction_BaseDateTime");

            modelBuilder.Entity<IssueTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.SourceAccountNumber).HasMaxLength(50);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.DocNumber).HasMaxLength(500);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.SecondDocNumber).HasMaxLength(500);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.PaymentId).HasMaxLength(500);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.SecondPaymentId).HasMaxLength(500);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.DestinationTransferInfoList).HasMaxLength(4000);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.BillSerialNumber).HasMaxLength(500);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.SecondaryBillSerialNumber).HasMaxLength(500);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<IssueTransaction>().Property(p => p.Branch).HasMaxLength(20);

            #endregion

            #region ReverseJobInfo

            modelBuilder.Entity<ReverseJobInfo>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ReverseJobInfo_TransactionId");

            modelBuilder.Entity<ReverseJobInfo>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ReverseJobInfo_InsertDate");

            modelBuilder.Entity<ReverseJobInfo>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ReverseJobInfo_TransactionId");

            modelBuilder.Entity<ReverseJobInfo>()
                .HasIndex(a => new { a.ModuleId })
                .HasName("IX_ReverseJobInfo_ModuleId")
                .HasFilter("[ModuleId] != 0");

            modelBuilder.Entity<ReverseJobInfo>()
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_ReverseJobInfo_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0");

            modelBuilder.Entity<ReverseJobInfo>()
                .HasIndex(a => new { a.RetryCount })
                .HasName("IX_ReverseJobInfo_RetryCount");

            modelBuilder.Entity<ReverseJobInfo>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ReverseJobInfo_RequestId");

            modelBuilder.Entity<ReverseJobInfo>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<ReverseJobInfo>().Property(p => p.EsbRequestZone).HasMaxLength(20);
            modelBuilder.Entity<ReverseJobInfo>().Property(p => p.RequestUrl).HasMaxLength(500);
            modelBuilder.Entity<ReverseJobInfo>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region BillChargeTransaction

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_BillChargeTransaction_TransactionId");

            modelBuilder.Entity<BillChargeTransaction>()
              .HasIndex(a => new { a.TransactionType })
              .HasName("IX_BillChargeTransaction_TransactionType");

            modelBuilder.Entity<BillChargeTransaction>()
              .HasIndex(a => new { a.Guid })
              .HasName("IX_BillChargeTransaction_Guid")
              .HasFilter("[Guid] IS NOT NULL");

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.PaymentId })
                .HasName("IX_BillChargeTransaction_PaymentId")
                .HasFilter("[PaymentId] IS NOT NULL");

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.BillId })
                .HasName("IX_BillChargeTransaction_BillId")
                .HasFilter("[BillId] IS NOT NULL");

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.TraceNo })
                .HasName("IX_BillChargeTransaction_TraceNo")
                .HasFilter("[TraceNo] IS NOT NULL");

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.ReferenceNo })
                .HasName("IX_BillChargeTransaction_ReferenceNo")
                .HasFilter("[ReferenceNo] IS NOT NULL");

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_BillChargeTransaction_InsertDate");

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_BillChargeTransaction_IsSuccess");

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_BillChargeTransaction_RequestId");

            modelBuilder.Entity<BillChargeTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_BillChargeTransaction_BaseDateTime");

            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.Guid).HasMaxLength(250);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.RequestDate).HasMaxLength(20);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.RequestTime).HasMaxLength(20);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.BranchIndex).HasMaxLength(50);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.RegionIndex).HasMaxLength(50);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.Amount).HasMaxLength(50);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.BillId).HasMaxLength(250);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.PaymentId).HasMaxLength(250);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.Period).HasMaxLength(20);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.OrganizationType).HasMaxLength(50);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.FileNumber).HasMaxLength(250);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.CompanyCode).HasMaxLength(50);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.PAN).HasMaxLength(30);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.ReferenceNo).HasMaxLength(250);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.TraceNo).HasMaxLength(250);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.TerminalType).HasMaxLength(50);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.ReceivedDt).HasMaxLength(30);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.jwtToken).HasMaxLength(500);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<BillChargeTransaction>().Property(p => p.TerminalId).HasMaxLength(50);

            #endregion

            #region ChargingTransaction

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ChargingTransaction_TransactionId");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_ChargingTransaction_TransactionType");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.Guid })
                .HasName("IX_ChargingTransaction_Guid")
                .HasFilter("[Guid] IS NOT NULL");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ChargingTransaction_InsertDate");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.ProductItems })
                .HasName("IX_ChargingTransaction_ProductItems")
                .HasFilter("[ProductItems] IS NOT NULL");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.TraceNo })
                .HasName("IX_ChargingTransaction_TraceNo")
                .HasFilter("[TraceNo] IS NOT NULL");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.ReferenceNo })
                .HasName("IX_ChargingTransaction_ReferenceNo")
                .HasFilter("[ReferenceNo] IS NOT NULL");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ChargingTransaction_IsSuccess");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ChargingTransaction_RequestId");

            modelBuilder.Entity<ChargingTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ChargingTransaction_BaseDateTime");

            modelBuilder.Entity<ChargingTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.SerialNum).HasMaxLength(500);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.Pin).HasMaxLength(500);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.TraceNo).HasMaxLength(250);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.ReferenceNo).HasMaxLength(250);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.ReceivedDt).HasMaxLength(30);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.Guid).HasMaxLength(250);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.ProductItems).HasMaxLength(250);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.CompanyCode).HasMaxLength(50);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.PAN).HasMaxLength(30);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.RequestDate).HasMaxLength(20);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.RequestTime).HasMaxLength(20);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.BranchIndex).HasMaxLength(50);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.RegionIndex).HasMaxLength(50);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.TerminalType).HasMaxLength(50);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.jwtToken).HasMaxLength(500);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<ChargingTransaction>().Property(p => p.TerminalId).HasMaxLength(50);

            #endregion

            #region PayaTransaction

            modelBuilder.Entity<PayaTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PayaTransaction_TransactionId");

            modelBuilder.Entity<PayaTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_PayaTransaction_TransactionType");

            modelBuilder.Entity<PayaTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_PayaTransaction_IsSuccess");

            modelBuilder.Entity<PayaTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PayaTransaction_InsertDate");

            modelBuilder.Entity<PayaTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_PayaTransaction_RequestId");

            modelBuilder.Entity<PayaTransaction>()
                .HasIndex(a => new { a.ActivationDateTime })
                .HasName("IX_PayaTransaction_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");

            modelBuilder.Entity<PayaTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_PayaTransaction_BaseDateTime");

            modelBuilder.Entity<PayaTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.TransferMoneyBillNumber).HasMaxLength(500);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.EndToEndId).HasMaxLength(500);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.CustomerNumber).HasMaxLength(50);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.DestinationIBAN).HasMaxLength(50);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.NationalCode).HasMaxLength(20);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.Amount).HasMaxLength(50);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.SourceDepositNumber).HasMaxLength(50);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.DepositIBAN).HasMaxLength(50);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.SpecialNumber).HasMaxLength(500);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.FullName).HasMaxLength(250);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.AccountType).HasMaxLength(50);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.DestAccount).HasMaxLength(50);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.ShaparakTrackingNumber).HasMaxLength(500);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.ShaparakReferenceNumber).HasMaxLength(500);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<PayaTransaction>().Property(p => p.Branch).HasMaxLength(20);

            #endregion

            #region SatnaTransaction

            modelBuilder.Entity<SatnaTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_SatnaTransaction_TransactionId");

            modelBuilder.Entity<SatnaTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_SatnaTransaction_TransactionType");

            modelBuilder.Entity<SatnaTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_SatnaTransaction_IsSuccess");

            modelBuilder.Entity<SatnaTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_SatnaTransaction_InsertDate");

            modelBuilder.Entity<SatnaTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_SatnaTransaction_RequestId");

            modelBuilder.Entity<SatnaTransaction>()
                .HasIndex(a => new { a.ActivationDateTime })
                .HasName("IX_SatnaTransaction_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");

            modelBuilder.Entity<SatnaTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_SatnaTransaction_BaseDateTime");

            modelBuilder.Entity<SatnaTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.CustomerNumber).HasMaxLength(50);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.DestinationIBAN).HasMaxLength(50);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.NationalCode).HasMaxLength(20);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.Amount).HasMaxLength(50);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.SourceDepositNumber).HasMaxLength(50);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.DepositIBAN).HasMaxLength(50);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.SpecialNumber).HasMaxLength(500);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.FullName).HasMaxLength(250);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.AccountType).HasMaxLength(50);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.DestAccount).HasMaxLength(50);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.Date).HasMaxLength(30);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.UserReferenceNumber).HasMaxLength(500);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<SatnaTransaction>().Property(p => p.Branch).HasMaxLength(20);

            #endregion

            #region TopUpTransaction

            modelBuilder.Entity<TopUpTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_TopUpTransaction_TransactionId");

            modelBuilder.Entity<TopUpTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_TopUpTransaction_TransactionType");

            modelBuilder.Entity<TopUpTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_TopUpTransaction_IsSuccess");

            modelBuilder.Entity<TopUpTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_TopUpTransaction_InsertDate");

            modelBuilder.Entity<TopUpTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_TopUpTransaction_RequestId");

            modelBuilder.Entity<TopUpTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_TopUpTransaction_BaseDateTime");

            modelBuilder.Entity<TopUpTransaction>()
                        .HasIndex(a => new { a.UserTid })
                        .HasName("IX_TopUpTransaction_UserTid");

            modelBuilder.Entity<TopUpTransaction>()
                        .HasIndex(a => new { a.ReferenceId })
                        .HasName("IX_TopUpTransaction_ReferenceId");
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.RefillTransactionId).HasMaxLength(500);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.Amount).HasMaxLength(50);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.MobileNumber).HasMaxLength(20);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.MobileNumber).HasMaxLength(20);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.TransactionDate).HasMaxLength(30);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.ChargeType).HasMaxLength(20);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.TerminalType).HasMaxLength(10);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.TerminalName).HasMaxLength(100);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.EchargeId).HasMaxLength(500);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.UserTid).HasMaxLength(50);
            modelBuilder.Entity<TopUpTransaction>().Property(p => p.ReferenceId).HasMaxLength(50);

            #endregion

            #region Notification

            modelBuilder.Entity<Notification>()
                .HasIndex(a => new { a.NotifKind })
                .HasName("IX_Notification_NotifKind");

            modelBuilder.Entity<Notification>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_Notification_InsertDate");

            modelBuilder.Entity<Notification>()
                .HasIndex(a => new { a.RetryCount })
                .HasName("IX_Notification_RetryCount");

            modelBuilder.Entity<Notification>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_Notification_RequestId");

            modelBuilder.Entity<Notification>()
                .HasIndex(a => new { a.ActivationDateTime })
                .HasName("IX_Notification_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");


            modelBuilder.Entity<Notification>().Property(p => p.Id).HasMaxLength(450);
            modelBuilder.Entity<Notification>().Property(p => p.Body).HasMaxLength(4000);
            modelBuilder.Entity<Notification>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region NotificationStory

            modelBuilder.Entity<NotificationStory>()
                .HasIndex(a => new { a.NotifKind })
                .HasName("IX_NotificationStory_NotifKind");

            modelBuilder.Entity<NotificationStory>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_NotificationStory_InsertDate");

            modelBuilder.Entity<NotificationStory>()
                .HasIndex(a => new { a.RetryCount })
                .HasName("IX_NotificationStory_RetryCount");

            modelBuilder.Entity<NotificationStory>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_NotificationStory_BaseDateTime");

            modelBuilder.Entity<NotificationStory>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_NotificationStory_RequestId");

            modelBuilder.Entity<NotificationStory>()
                .HasIndex(a => new { a.ActivationDateTime })
                .HasName("IX_NotificationStory_ActivationDateTime")
                .HasFilter("[ActivationDateTime] IS NOT NULL");

            modelBuilder.Entity<NotificationStory>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<NotificationStory>().Property(p => p.RequestBody).HasMaxLength(4000);
            modelBuilder.Entity<NotificationStory>().Property(p => p.RequestBody).HasMaxLength(4000);
            modelBuilder.Entity<NotificationStory>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region ChequeWithrawTransaction

            modelBuilder.Entity<ChequeWithrawTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ChequeWithrawTransaction_TransactionId");

            modelBuilder.Entity<ChequeWithrawTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_ChequeWithrawTransaction_TransactionType");

            modelBuilder.Entity<ChequeWithrawTransaction>()
                .HasIndex(a => new { a.TransactionCode })
                .HasName("IX_ChequeWithrawTransaction_TransactionCode")
                .HasFilter("[TransactionCode] IS NOT NULL");

            modelBuilder.Entity<ChequeWithrawTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ChequeWithrawTransaction_IsSuccess");

            modelBuilder.Entity<ChequeWithrawTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ChequeWithrawTransaction_InsertDate");

            modelBuilder.Entity<ChequeWithrawTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ChequeWithrawTransaction_RequestId");

            modelBuilder.Entity<ChequeWithrawTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ChequeWithrawTransaction_BaseDateTime");

            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.Serial).HasMaxLength(500);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.Seri).HasMaxLength(500);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.SayadNumber).HasMaxLength(500);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.Date).HasMaxLength(30);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CarrierName).HasMaxLength(250);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CarrierLastName).HasMaxLength(250);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CarrierPostalCode).HasMaxLength(30);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CurrencySwiftCode).HasMaxLength(30);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CarrierNationalCode).HasMaxLength(20);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CreditorDepositNumber).HasMaxLength(50);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CommittedDepositNumber).HasMaxLength(50);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CarrierNationalityIsoCode).HasMaxLength(30);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.DocumentComment).HasMaxLength(4000);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.TypeOfCreditorCustomer).HasMaxLength(10);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CreditorNationalCode).HasMaxLength(20);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CreditorMobileNumber).HasMaxLength(20);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CreditorPostalCode).HasMaxLength(30);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CarrierAddress).HasMaxLength(500);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.CarrierMobileNumber).HasMaxLength(20);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<ChequeWithrawTransaction>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region AssuranceEditTransaction

            modelBuilder.Entity<AssuranceEditTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_AssuranceEditTransaction_TransactionId");

            modelBuilder.Entity<AssuranceEditTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_AssuranceEditTransaction_TransactionType");

            modelBuilder.Entity<AssuranceEditTransaction>()
                .HasIndex(a => new { a.Serial })
                .HasName("IX_AssuranceEditTransaction_Serial")
                .HasFilter("[Serial] IS NOT NULL");

            modelBuilder.Entity<AssuranceEditTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_AssuranceEditTransaction_InsertDate");

            modelBuilder.Entity<AssuranceEditTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_AssuranceEditTransaction_IsSuccess");

            modelBuilder.Entity<AssuranceEditTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_AssuranceEditTransaction_RequestId");

            modelBuilder.Entity<AssuranceEditTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_AssuranceEditTransaction_BaseDateTime");

            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.InsuranceDate).HasMaxLength(30);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.InsuranceDeadLine).HasMaxLength(30);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.InsuranceNumber).HasMaxLength(500);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.InsuranceCompany).HasMaxLength(250);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.Serial).HasMaxLength(500);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.CustomerAccount).HasMaxLength(50);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.CustomerComment).HasMaxLength(4000);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.InsurerAccount).HasMaxLength(50);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.InsurerComment).HasMaxLength(4000);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.BankShare).HasMaxLength(50);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.BankAccount).HasMaxLength(50);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.BankComment).HasMaxLength(4000);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<AssuranceEditTransaction>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region AssuranceTransaction

            modelBuilder.Entity<AssuranceTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_AssuranceTransaction_TransactionId");

            modelBuilder.Entity<AssuranceTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_AssuranceTransaction_TransactionType");

            modelBuilder.Entity<AssuranceTransaction>()
                .HasIndex(a => new { a.Serial })
                .HasName("IX_AssuranceTransaction_Serial")
                .HasFilter("[Serial] IS NOT NULL");

            modelBuilder.Entity<AssuranceTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_AssuranceTransaction_InsertDate");

            modelBuilder.Entity<AssuranceTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_AssuranceTransaction_IsSuccess");

            modelBuilder.Entity<AssuranceTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_AssuranceTransaction_RequestId");

            modelBuilder.Entity<AssuranceTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_AssuranceTransaction_BaseDateTime");

            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.InsuranceDate).HasMaxLength(30);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.InsuranceDeadLine).HasMaxLength(30);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.InsuranceNumber).HasMaxLength(500);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.InsuranceCompany).HasMaxLength(250);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.Serial).HasMaxLength(500);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.CustomerAccount).HasMaxLength(50);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.CustomerComment).HasMaxLength(4000);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.InsurerAccount).HasMaxLength(50);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.InsurerComment).HasMaxLength(4000);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.BankShare).HasMaxLength(50);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.BankAccount).HasMaxLength(50);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.BankComment).HasMaxLength(4000);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<AssuranceTransaction>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region InstallmentPaymentTransaction

            modelBuilder.Entity<InstallmentPaymentTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_InstallmentPaymentTransaction_TransactionId");

            modelBuilder.Entity<InstallmentPaymentTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_InstallmentPaymentTransaction_TransactionType");

            modelBuilder.Entity<InstallmentPaymentTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_InstallmentPaymentTransaction_IsSuccess");

            modelBuilder.Entity<InstallmentPaymentTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_InstallmentPaymentTransaction_InsertDate");

            modelBuilder.Entity<InstallmentPaymentTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_InstallmentPaymentTransaction_RequestId");

            modelBuilder.Entity<InstallmentPaymentTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_InstallmentPaymentTransaction_BaseDateTime");

            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.SourceAccount).HasMaxLength(50);
            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.EffectiveDate).HasMaxLength(30);
            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.FileNumber).HasMaxLength(500);
            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.Type).HasMaxLength(250);
            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<InstallmentPaymentTransaction>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region ProxyReverseTransaction

            modelBuilder.Entity<ProxyReverseTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ProxyReverseTransaction_TransactionId");

            modelBuilder.Entity<ProxyReverseTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ProxyReverseTransaction_InsertDate");

            modelBuilder.Entity<ProxyReverseTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ProxyReverseTransaction_RequestId");

            modelBuilder.Entity<ProxyReverseTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<ProxyReverseTransaction>().Property(p => p.RequestUrl).HasMaxLength(500);
            modelBuilder.Entity<ProxyReverseTransaction>().Property(p => p.RequestZone).HasMaxLength(20);
            modelBuilder.Entity<ProxyReverseTransaction>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region TransferCardTransaction

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.IsShaparak })
                .HasName("IX_TransferCardTransaction_TransactionId");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.AutoVerify })
                .HasName("IX_TransferCardTransaction_AutoVerify");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.IsShaparak })
                .HasName("IX_TransferCardTransaction_IsShaparak");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.RegistrationDate })
                .HasName("IX_TransferCardTransaction_RegistrationDate");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_TransferCardTransaction_TransactionType");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_TransferCardTransaction_InsertDate");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.ReferenceNumber })
                .HasName("IX_TransferCardTransaction_ReferenceNumber");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.ApprovalCode })
                .HasName("IX_TransferCardTransaction_ApprovalCode");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.SourceBin })
                .HasName("IX_TransferCardTransaction_SourceBin");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_TransferCardTransaction_RequestId");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_TransferCardTransaction_BaseDateTime");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.CardId })
                .HasName("IX_TransferCardTransaction_CardId");

            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.CardHolderName).HasMaxLength(250);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.EncryptSourcePAN).HasMaxLength(500);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.HashSourcePAN).HasMaxLength(250);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.MaskSourcePAN).HasMaxLength(30);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.EncryptDestinationPAN).HasMaxLength(500);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.HashDestinationPAN).HasMaxLength(250);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.MaskDestinationPAN).HasMaxLength(30);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.SecurityControl).HasMaxLength(5);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.SpecialNumber).HasMaxLength(250);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.ClientIp).HasMaxLength(20);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.MerchantId).HasMaxLength(20);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.TermId).HasMaxLength(10);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.TerminalType).HasMaxLength(50);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.ShaparakTID).HasMaxLength(250);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.ReferenceNumber).HasMaxLength(250);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.ApprovalCode).HasMaxLength(250);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.AdditionalResponseData).HasMaxLength(4000);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.SecurityFactor).HasMaxLength(4000);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.Error).HasMaxLength(4000);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.SourceBin).HasMaxLength(6);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<TransferCardTransaction>().Property(p => p.CardId).HasMaxLength(30);

            #endregion

            #region IssueSecondCardTransaction

            modelBuilder.Entity<IssueSecondaryCard>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_IssueSecondaryCard_TransactionId");

            modelBuilder.Entity<IssueSecondaryCard>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_IssueSecondaryCard_TransactionType");

            modelBuilder.Entity<IssueSecondaryCard>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_IssueSecondaryCard_IsSuccess");

            modelBuilder.Entity<IssueSecondaryCard>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_IssueSecondaryCard_InsertDate");

            modelBuilder.Entity<IssueSecondaryCard>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_IssueSecondaryCard_RequestId");

            modelBuilder.Entity<IssueSecondaryCard>()
                .HasIndex(a => new { a.CardNumber })
                .HasName("IX_IssueSecondaryCard_CardNumber");

            modelBuilder.Entity<IssueSecondaryCard>()
                .HasIndex(a => new { a.DepositNumber })
                .HasName("IX_IssueSecondaryCard_DepositNumber");

            modelBuilder.Entity<TransferCardTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_IssueSecondaryCard_BaseDateTime");

            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.PersianName).HasMaxLength(300);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.EnglishName).HasMaxLength(300);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.IssueDate).HasMaxLength(50);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.ExpireDate).HasMaxLength(50);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.CustomerNumber).HasMaxLength(50);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.NationalId).HasMaxLength(20);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.CardNumber).HasMaxLength(20);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.BranchCode).HasMaxLength(20);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.BranchName).HasMaxLength(100);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.CardGroupName).HasMaxLength(100);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.DocNumbers).HasMaxLength(450);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.DepositNumber).HasMaxLength(50);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.Crmno).HasMaxLength(50);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.MaknaCode).HasMaxLength(50);
            modelBuilder.Entity<IssueSecondaryCard>().Property(p => p.RequestId).HasMaxLength(500);


            #endregion

            #region TransactionId

            modelBuilder.Entity<TransactionId>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_TransactionId_InsertDate");

            modelBuilder.Entity<TransactionId>().Property(p => p.Id).HasMaxLength(450);

            #endregion

            #region FailedReverseJobInfo

            modelBuilder.Entity<FailedReverseJobInfo>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_FailedReverseJobInfo_TransactionId");

            modelBuilder.Entity<FailedReverseJobInfo>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_FailedReverseJobInfo_InsertDate");

            modelBuilder.Entity<FailedReverseJobInfo>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_FailedReverseJobInfo_TransactionId");

            modelBuilder.Entity<FailedReverseJobInfo>()
                .HasIndex(a => new { a.ModuleId })
                .HasName("IX_FailedReverseJobInfo_ModuleId")
                .HasFilter("[ModuleId] != 0");

            modelBuilder.Entity<FailedReverseJobInfo>()
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_FailedReverseJobInfo_ModuleApiId")
                .HasFilter("[ModuleApiId] != 0");

            modelBuilder.Entity<FailedReverseJobInfo>()
                .HasIndex(a => new { a.RetryCount })
                .HasName("IX_FailedReverseJobInfo_RetryCount");

            modelBuilder.Entity<FailedReverseJobInfo>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_FailedReverseJobInfo_RequestId");

            modelBuilder.Entity<FailedReverseJobInfo>()
                .HasIndex(a => new { a.Status })
                .HasName("IX_FailedReverseJobInfo_Status");

            modelBuilder.Entity<FailedReverseJobInfo>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<FailedReverseJobInfo>().Property(p => p.EsbRequestZone).HasMaxLength(20);
            modelBuilder.Entity<FailedReverseJobInfo>().Property(p => p.RequestUrl).HasMaxLength(500);
            modelBuilder.Entity<FailedReverseJobInfo>().Property(p => p.RequestId).HasMaxLength(500);
            #endregion

            #region DepositStateChangesTransaction

            modelBuilder.Entity<DepositStateChangesTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_DepositStateChangesTransaction_TransactionId");

            modelBuilder.Entity<DepositStateChangesTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_DepositStateChangesTransaction_TransactionType");

            modelBuilder.Entity<DepositStateChangesTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_DepositStateChangesTransaction_IsSuccess");

            modelBuilder.Entity<DepositStateChangesTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_DepositStateChangesTransaction_InsertDate");

            modelBuilder.Entity<DepositStateChangesTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_DepositStateChangesTransaction_RequestId");

            modelBuilder.Entity<DepositStateChangesTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_DepositStateChangesTransaction_BaseDateTime");

            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.AccountNumber).HasMaxLength(50);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.DueDate).HasMaxLength(30);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.LetterNumber).HasMaxLength(500);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.PersonCode).HasMaxLength(50);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<DepositStateChangesTransaction>().Property(p => p.BlockLetterNumber).HasMaxLength(50);

            #endregion

            #region IssuTransactionDetails         
            modelBuilder.Entity<IssueTransactionDetail>().Property(p => p.IsDeptor).IsRequired();
            modelBuilder.Entity<IssueTransactionDetail>().Property(p => p.AccountNumber).HasMaxLength(50);
            modelBuilder.Entity<IssueTransactionDetail>().Property(p => p.BranchCode).HasMaxLength(50);
            modelBuilder.Entity<IssueTransactionDetail>().Property(p => p.Comment).HasMaxLength(4000);
            modelBuilder.Entity<IssueTransactionDetail>().Property(p => p.DocumentItemType).HasMaxLength(50);

            modelBuilder.Entity<IssueTransactionDetail>()
                .HasKey(e => e.Id)
                .HasName("PK_IssueTransactionDetail");

            modelBuilder.Entity<IssueTransactionDetail>()
              .HasOne(p => p.IssueTransaction)
              .WithMany(b => b.IssueTransactionDetails);

            modelBuilder.Entity<IssueTransactionDetail>()
                .HasIndex(a => new { a.AccountNumber })
                .HasName("IX_IssueTransactionDetail_AccountNumber");

            modelBuilder.Entity<IssueTransactionDetail>()
                .HasIndex(a => new { a.BranchCode })
                .HasName("IX_IssueTransactionDetail_BranchCode");

            modelBuilder.Entity<IssueTransactionDetail>()
                 .HasIndex(a => new { a.DocumentItemType })
                 .HasName("IX_IssueTransactionDetail_DocumentItemType");

            modelBuilder.Entity<IssueTransactionDetail>()
                .HasIndex(a => new { a.IssueTransactionId })
                .HasName("IX_IssueTransactionDetail_IssueTransactionId");

            modelBuilder.Entity<IssueTransactionDetail>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_IssueTransactionDetail_InsertDate");

            modelBuilder.Entity<IssueTransactionDetail>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_IssueTransactionDetail_BaseDateTime");
            #endregion

            #region ReceivePodInstallmentTransaction

            modelBuilder.Entity<ReceivePodInstallmentTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_ReceivePodInstallmentTransaction_TransactionId");

            modelBuilder.Entity<ReceivePodInstallmentTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_ReceivePodInstallmentTransaction_TransactionType");

            modelBuilder.Entity<ReceivePodInstallmentTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_ReceivePodInstallmentTransaction_IsSuccess");

            modelBuilder.Entity<ReceivePodInstallmentTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_ReceivePodInstallmentTransaction_InsertDate");

            modelBuilder.Entity<ReceivePodInstallmentTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_ReceivePodInstallmentTransaction_RequestId");

            modelBuilder.Entity<ReceivePodInstallmentTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_ReceivePodInstallmentTransaction_BaseDateTime");

            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.SourceAccount).HasMaxLength(50);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.TransactionCode).HasMaxLength(500);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.EffectiveDate).HasMaxLength(30);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.FileNumber).HasMaxLength(500);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.Type).HasMaxLength(250);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.AssuranceSerials).HasMaxLength(1500);
            modelBuilder.Entity<ReceivePodInstallmentTransaction>().Property(p => p.UsedCosts).HasMaxLength(1500);

            #endregion

            #region DirectChargingTransaction

            modelBuilder.Entity<DirectChargingTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_DirectChargingTransactions_TransactionId");

            modelBuilder.Entity<DirectChargingTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_DirectChargingTransactions_TransactionType");

            modelBuilder.Entity<DirectChargingTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_DirectChargingTransactions_IsSuccess");

            modelBuilder.Entity<DirectChargingTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_DirectChargingTransactions_InsertDate");

            modelBuilder.Entity<DirectChargingTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_DirectChargingTransactions_RequestId");

            modelBuilder.Entity<DirectChargingTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_DirectChargingTransactions_BaseDateTime");

            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.Guid).HasMaxLength(50);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.ProductId).HasMaxLength(10);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.PAN).HasMaxLength(50);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.MobileNumber).HasMaxLength(20);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.NationalCode).HasMaxLength(20);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.Desc).HasMaxLength(400);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.TraceNo).HasMaxLength(50);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.ReferenceNo).HasMaxLength(50);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.BranchIndex).HasMaxLength(20);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.RegionIndex).HasMaxLength(20);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.RequestDate).HasMaxLength(20);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.RequestTime).HasMaxLength(20);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.TerminalType).HasMaxLength(10);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.Sender).HasMaxLength(50);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.ReceivedDt).HasMaxLength(50);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.JwtToken).HasMaxLength(500);
            modelBuilder.Entity<DirectChargingTransaction>().Property(p => p.ErrorCode).HasMaxLength(30);

            #endregion

            #region CyberCardTransaction

            modelBuilder.Entity<CyberCardTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CyberCardTransactions_TransactionId");

            modelBuilder.Entity<CyberCardTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CyberCardTransactions_TransactionType");

            modelBuilder.Entity<CyberCardTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CyberCardTransactions_IsSuccess");

            modelBuilder.Entity<CyberCardTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CyberCardTransactions_InsertDate");

            modelBuilder.Entity<CyberCardTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CyberCardTransactions_RequestId");

            modelBuilder.Entity<CyberCardTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CyberCardTransactions_BaseDateTime");

            modelBuilder.Entity<CyberCardTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<CyberCardTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<CyberCardTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<CyberCardTransaction>().Property(p => p.ReferenceNumber).HasMaxLength(50);
            modelBuilder.Entity<CyberCardTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);

            #endregion

            #region AsyncRequest

            modelBuilder.Entity<AsyncRequest>()
                .HasIndex(a => new { a.TrackerId })
                .HasName("IX_AsyncRequest_TrackerId");

            modelBuilder.Entity<AsyncRequest>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_AsyncRequest_RequestId")
                .IsUnique();

            modelBuilder.Entity<AsyncRequest>()
                .HasIndex(a => new { a.ClientId })
                .HasName("IX_AsyncRequest_ClientId");

            modelBuilder.Entity<AsyncRequest>()
                .HasIndex(a => new { a.ModuleApiId })
                .HasName("IX_AsyncRequest_ModuleApiId");

            modelBuilder.Entity<AsyncRequest>()
                .HasIndex(a => new { a.RegistrationDate })
                .HasName("IX_AsyncRequest_RegistrationDate");

            modelBuilder.Entity<AsyncRequest>()
                .HasIndex(a => new { a.CompleteDate })
                .HasName("IX_AsyncRequest_CompleteDate");

            modelBuilder.Entity<AsyncRequest>().Property(p => p.TrackerId).HasMaxLength(450);
            modelBuilder.Entity<AsyncRequest>().Property(p => p.RequestId).HasMaxLength(500);
            #endregion

            #region CharityPaymentTransaction

            modelBuilder.Entity<CharityPaymentTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_CharityPaymentTransactions_TransactionId");

            modelBuilder.Entity<CharityPaymentTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_CharityPaymentTransactions_TransactionType");

            modelBuilder.Entity<CharityPaymentTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_CharityPaymentTransactions_IsSuccess");

            modelBuilder.Entity<CharityPaymentTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CharityPaymentTransactions_InsertDate");

            modelBuilder.Entity<CharityPaymentTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_CharityPaymentTransactions_RequestId");

            modelBuilder.Entity<CharityPaymentTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_CharityPaymentTransactions_BaseDateTime");

            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.Amount).HasMaxLength(50);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.Guid).HasMaxLength(50);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.CompanyCode).HasMaxLength(10);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.ProductId).HasMaxLength(10);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.PAN).HasMaxLength(50);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.TraceNo).HasMaxLength(50);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.ReferenceNo).HasMaxLength(50);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.RequestDate).HasMaxLength(20);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.RequestTime).HasMaxLength(20);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.TerminalType).HasMaxLength(10);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.Sender).HasMaxLength(50);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.ReceivedDt).HasMaxLength(50);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.JwtToken).HasMaxLength(500);
            modelBuilder.Entity<CharityPaymentTransaction>().Property(p => p.ErrorCode).HasMaxLength(30);

            #endregion

            #region BcpTopupTransaction

            modelBuilder.Entity<BcpTopupTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_BcpTopupTransactions_TransactionId");

            modelBuilder.Entity<BcpTopupTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_BcpTopupTransactions_TransactionType");

            modelBuilder.Entity<BcpTopupTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_BcpTopupTransactions_IsSuccess");

            modelBuilder.Entity<BcpTopupTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_BcpTopupTransactions_InsertDate");

            modelBuilder.Entity<BcpTopupTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_BcpTopupTransactions_RequestId");

            modelBuilder.Entity<BcpTopupTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_BcpTopupTransactions_BaseDateTime");

            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.Guid).HasMaxLength(50);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.Sender).HasMaxLength(50);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.JwtToken).HasMaxLength(500);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.ProductId).HasMaxLength(10);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.PAN).HasMaxLength(50);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.MobileNumber).HasMaxLength(20);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.ChargeMobileNumber).HasMaxLength(20);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.TraceNo).HasMaxLength(50);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.ReferenceNo).HasMaxLength(50);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.RequestDate).HasMaxLength(20);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.RequestTime).HasMaxLength(20);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.TerminalType).HasMaxLength(10);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.TerminalCode).HasMaxLength(10);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.ReceivedDt).HasMaxLength(50);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.ErrorCode).HasMaxLength(30);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.Amount).HasMaxLength(50);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.ChargeType).HasMaxLength(10);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.TopupType).HasMaxLength(10);
            modelBuilder.Entity<BcpTopupTransaction>().Property(p => p.OperatorId).HasMaxLength(10);

            #endregion

            #region PinChargePurchaseTransaction

            modelBuilder.Entity<PinChargePurchaseTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PinChargePurchaseTransaction_TransactionId");

            modelBuilder.Entity<PinChargePurchaseTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_PinChargePurchaseTransaction_TransactionType");

            modelBuilder.Entity<PinChargePurchaseTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_PinChargePurchaseTransaction_IsSuccess");

            modelBuilder.Entity<PinChargePurchaseTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PinChargePurchaseTransaction_InsertDate");

            modelBuilder.Entity<PinChargePurchaseTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_PinChargePurchaseTransaction_RequestId");

            modelBuilder.Entity<PinChargePurchaseTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_PinChargePurchaseTransaction_BaseDateTime");

            modelBuilder.Entity<PinChargePurchaseTransaction>()
                        .HasIndex(a => new { a.UserTid })
                        .HasName("IX_PinChargePurchaseTransaction_UserTid");

            modelBuilder.Entity<PinChargePurchaseTransaction>()
                        .HasIndex(a => new { a.ReferenceId })
                        .HasName("IX_PinChargePurchaseTransaction_ReferenceId");

            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.ReferenceId).HasMaxLength(50);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.NationalCode).HasMaxLength(20);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.Count).HasMaxLength(10);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.ProductId).HasMaxLength(10);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.UserTid).HasMaxLength(50);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.MobileNumber).HasMaxLength(20);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.EChargeId).HasMaxLength(500);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<PinChargePurchaseTransaction>().Property(p => p.RequestId).HasMaxLength(500);

            #endregion

            #region PinChargeVoucher
            modelBuilder.Entity<PinChargeVoucher>()
                .HasKey(e => e.Id)
                .HasName("PK_PinChargeVoucher");

            modelBuilder.Entity<PinChargeVoucher>()
              .HasOne(v => v.PinChargePurchaseTransaction)
              .WithMany(p => p.PinChargeVouchers);

            modelBuilder.Entity<PinChargeVoucher>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PinChargeVoucher_InsertDate");

            modelBuilder.Entity<PinChargeVoucher>()
               .HasIndex(a => new { a.BaseDateTime })
               .HasName("IX_PinChargeVoucher_BaseDateTime");

            modelBuilder.Entity<PinChargeVoucher>().Property(p => p.Pin).HasMaxLength(2000);
            modelBuilder.Entity<PinChargeVoucher>().Property(p => p.Serial).HasMaxLength(2000);

            #endregion

            #region SatnaB2CTransaction

            modelBuilder.Entity<SatnaB2CTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_SatnaB2CTransactions_TransactionId");

            modelBuilder.Entity<SatnaB2CTransaction>()
                .HasIndex(a => new { a.TransactionType })
                .HasName("IX_SatnaB2CTransactions_TransactionType");

            modelBuilder.Entity<SatnaB2CTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_SatnaB2CTransactions_IsSuccess");

            modelBuilder.Entity<SatnaB2CTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_CSatnaB2CTransactions_InsertDate");

            modelBuilder.Entity<SatnaB2CTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_SatnaB2CTransactions_RequestId");

            modelBuilder.Entity<SatnaB2CTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_SatnaB2CTransactions_BaseDateTime");

            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.Amount).HasMaxLength(50);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.SourceAccount).HasMaxLength(50);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.DetailType).HasMaxLength(50);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.RecieverFamilyNameOrCompanyName).HasMaxLength(250);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.RecieverNameOrCompanyType).HasMaxLength(250);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.DestinationIban).HasMaxLength(50);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.InstructionId).HasMaxLength(250);
            modelBuilder.Entity<SatnaB2CTransaction>().Property(p => p.RecieverNationalCode).HasMaxLength(50);


            #endregion

            #region PolPaymentOrderTransaction

            modelBuilder.Entity<PolPaymentOrderTransaction>()
                .HasIndex(a => new { a.TransactionId })
                .HasName("IX_PolPaymentOrderTransaction_TransactionId");

            modelBuilder.Entity<PolPaymentOrderTransaction>()
                .HasIndex(a => new { a.IsSuccess })
                .HasName("IX_PolPaymentOrderTransaction_IsSuccess");

            modelBuilder.Entity<PolPaymentOrderTransaction>()
                .HasIndex(a => new { a.CreateDateTime })
                .HasName("IX_PolPaymentOrderTransaction_CreateDateTime");

            modelBuilder.Entity<PolPaymentOrderTransaction>()
                .HasIndex(a => new { a.InsertDate })
                .HasName("IX_PolPaymentOrderTransaction_InsertDate");

            modelBuilder.Entity<PolPaymentOrderTransaction>()
                .HasIndex(a => new { a.RequestId })
                .HasName("IX_PolPaymentOrderTransaction_RequestId");

            modelBuilder.Entity<PolPaymentOrderTransaction>()
                .HasIndex(a => new { a.BaseDateTime })
                .HasName("IX_PolPaymentOrderTransaction_BaseDateTime");

            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.TransactionId).HasMaxLength(450);
            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.ErrorCode).HasMaxLength(50);
            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.Message).HasMaxLength(4000);
            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.RequestId).HasMaxLength(500);
            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.Identifier).HasMaxLength(500);
            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.CustomerNumber).HasMaxLength(50);
            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.DestIBAN).HasMaxLength(50);
            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.Description).HasMaxLength(4000);
            modelBuilder.Entity<PolPaymentOrderTransaction>().Property(p => p.ReferenceNumber).HasMaxLength(500);

            #endregion
        }
    }
}
