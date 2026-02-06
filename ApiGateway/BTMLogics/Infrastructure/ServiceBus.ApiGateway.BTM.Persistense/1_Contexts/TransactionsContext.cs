using BTM.Domain.ArdPayments.Entities;
using BTM.Domain.AssuranceTransactions;
using BTM.Domain.AsyncInqueryRequest;
using BTM.Domain.AsyncRequests;
using BTM.Domain.BcpTopupTransactions;
using BTM.Domain.BillChargeTransactions;
using BTM.Domain.BillPaymentTransaction;
using BTM.Domain.BlockCredit;
using BTM.Domain.CancelTransferPayaTransactions;
using BTM.Domain.CashInChequeTransactions;
using BTM.Domain.CashingChequeTransactions;
using BTM.Domain.ChakadTransactions;
using BTM.Domain.ChargeCardTransaction;
using BTM.Domain.ChargeTopupPaymentTransaction;
using BTM.Domain.ChargingTransactions;
using BTM.Domain.CharityPaymentTransactions;
using BTM.Domain.ChequeWithrawTransactions;
using BTM.Domain.CommissionTransactions;
using BTM.Domain.CompleteSettlementTransactions;
using BTM.Domain.CreateToGrantLoanTransactions;
using BTM.Domain.CurrencyExchangeRequestAndGetResponseTransactions;
using BTM.Domain.CyberCardTransactions;
using BTM.Domain.DepositStateChangesTransactions;
using BTM.Domain.DepositUsageTransactions;
using BTM.Domain.DirectChargingTransactions;
using BTM.Domain.EndpointRequestLogs;
using BTM.Domain.FailedReverseJobInfos;
using BTM.Domain.FileTransactions;
using BTM.Domain.FinalizePromissoryHovitaV3Transactions;
using BTM.Domain.FinalizePromissoryV3Transactions;
using BTM.Domain.FinalizePublishPromissoryTransactions;
using BTM.Domain.GetFollowCdTransactions;
using BTM.Domain.GroupPaymentTransactions;
using BTM.Domain.HearBeats;
using BTM.Domain.InstallmentPaymentTransactions;
using BTM.Domain.IPGTransactions;
using BTM.Domain.IssueInterestDocumentTransactions;
using BTM.Domain.IssueSecondaryCards;
using BTM.Domain.IssueTransactions;
using BTM.Domain.Notifications;
using BTM.Domain.OpeningLongTermDepositTransactions;
using BTM.Domain.PayaSatnaAsyncTransactions;
using BTM.Domain.PayaTransactions;
using BTM.Domain.PayFacilityTransactions;
using BTM.Domain.PaymentAndIssueThirdPartyInsuranceTransactions;
using BTM.Domain.PinChargePurchaseTransactions;
using BTM.Domain.PodIssueDocumentTransaction;
using BTM.Domain.PodSettlementIssueDocTransactions;
using BTM.Domain.PodTransferMoneyTransactions;
using BTM.Domain.PolPaymentOrderTransactions;
using BTM.Domain.ProxyReverseTransactions;
using BTM.Domain.ReceivePodInstallmentTransactions;
using BTM.Domain.RejectSettlementTransaction;
using BTM.Domain.ReverseJobInfos;
using BTM.Domain.SatnaB2BTransactions;
using BTM.Domain.SatnaB2CTransactions;
using BTM.Domain.SatnaTransactions;
using BTM.Domain.ScoreUsageTransactions;
using BTM.Domain.TaxPayerTransactions;
using BTM.Domain.ThirdPartyPaymentTransactions;
using BTM.Domain.TopUpTransactions;
using BTM.Domain.TransactionIds;
using BTM.Domain.Transactions;
using BTM.Domain.TransferCards;
using BTM.Domain.WalletTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Chakad;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.Ipg;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.SqlConfiguration.TaxPayer;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Diagnostics;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts
{
    public class TransactionsContext : DbContext
    {
        protected string _cConnectionString;
        protected static string btmDefaultConnectionString;
        //protected readonly IConfiguration _configuration;
        protected readonly ILoggerFactory _loggerFactory;
        protected static IConfiguration _appsettings;

        public TransactionsContext(string cConnectionString, ILoggerFactory loggerFactory)
        {
            _cConnectionString = cConnectionString;
            _loggerFactory = loggerFactory;
        }

        //---- todo: temp - for btm
        public TransactionsContext()
        {
            _cConnectionString = btmDefaultConnectionString;
            //_appsettings = new ConfigurationBuilder()
            //			   .AddJsonFile("appsettings.json")
            //			   .Build();
        }

        public TransactionsContext(string cConnectionString, ILoggerFactory loggerFactory, IConfiguration appsettings)
        {
            _cConnectionString = cConnectionString;
            //_configuration = new ConfigurationBuilder()
            //                .AddJsonFile("appsettings.json")
            //                .Build();
            _appsettings = appsettings;
            _loggerFactory = loggerFactory;
        }

        public static void SetConnectionString(string cConnectionString, IConfiguration appsettings)
        {
            if (string.IsNullOrEmpty(cConnectionString))
                throw new ArgumentNullException("ConnectionString can't be null");

            btmDefaultConnectionString = cConnectionString;
            _appsettings = appsettings;
        }

        public DbSet<HeartBeat> HeartBeats { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<TransactionTracker> TransactionTrackers { get; set; }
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
        public DbSet<PayaSatnaAsyncTransaction> PayaSatnaAsyncTransactions { get; set; }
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
        public DbSet<CancelTransferPayaTransaction> CancelTransferPayaTransaction { get; set; }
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
        public DbSet<SatnaB2BTransaction> SatnaB2BTransactions { get; set; }
        public DbSet<FileTransaction> FileTransactions { get; set; }
        public DbSet<CommissionTransaction> CommissionTransactions { get; set; }
        public DbSet<ChargeTopupPaymentTransaction> ChargeTopupPaymentTransactions { get; set; }
        public DbSet<BillPaymentTransaction> BillPaymentTransactions { get; set; }
        public DbSet<ThirdPartyPaymentTransaction> ThirdPartyPaymentTransactions { get; set; }
        public DbSet<EndpointRequestLog> EndpointRequestLogs { get; set; }
        public DbSet<PodTransferMoneyTransaction> PodTransferMoneyTransactions { get; set; }
        public DbSet<CreateToGrantLoanTransaction> CreateToGrantLoanTransactions { get; set; }
        public DbSet<BtmExceptionPool> BTMExceptionPools { get; set; }
        public DbSet<ChargeCardTransaction> ChargeCardTransactions { get; set; }
        public DbSet<FinalizePublishPromissoryTransaction> FinalizePublishPromissoryTransactions { get; set; }
        public DbSet<FinalizePromissoryV3Transaction> FinalizePromissoryV3Transactions { get; set; }
        public DbSet<FinalizePromissoryHovitaV3Transaction> FinalizePromissoryHovitaV3Transactions { get; set; }
        public DbSet<PaymentAndIssueThirdPartyInsuranceTransaction> PaymentAndIssueThirdPartyInsuranceTransactions { get; set; }
        public DbSet<GetFollowCdTransaction> GetFollowCdTransactions { get; set; }
        public DbSet<ScoreUsageTransaction> ScoreUsageTransactions { get; set; }
        public DbSet<GroupPaymentTransaction> GroupPaymentTransactions { get; set; }
        public DbSet<CurrencyExchangeTransaction> CurrencyExchangeTransactions { get; set; }
        public DbSet<IPGTransaction> IPGTransactions { get; set; }
        public DbSet<IPGCardInfoDetail> IPGCardInfoDetails { get; set; }
        public DbSet<ChakadActivationTransaction> ChakadActivationTransactions { get; set; }
        public DbSet<ChakadCustomerDetail> ChakadCustomerDetails { get; set; }
        //public DbSet<SameSessionTransaction> SameSessionTransactions { get; set; }
        public DbSet<ChakadChequeIssueTransaction> ChakadChequeIssueTransactions { get; set; }
        public DbSet<WalletTransaction> WalletTransactions { get; set; }
        public DbSet<CompleteSettlementTransaction> CompleteSettlementTransactions { get; set; }
        public DbSet<OpeningLongTermDepositTransaction> OpeningLongTermDepositTransactions { get; set; }
        public DbSet<PodIssueDocumentTransaction> PodIssueDocumentTransaction { get; set; }
        public DbSet<IPGTransferCardDetail> IPGTransferCardDetails { get; set; }
        public DbSet<IPGInstallmentPaymentDetail> IPGInstallmentPaymentDetails { get; set; }
        public DbSet<IPGGetBalanceDetail> IPGGetBalanceDetails { get; set; }
        public DbSet<IPGGetStatementDetail> IPGGetStatementDetails { get; set; }
        public DbSet<IPGGetAccountInformationDetail> IPGGetAccountInformationDetails { get; set; }
        public DbSet<TaxPayerBankRequestTransaction> TaxPayerBankRequestTransactions { get; set; }
        public DbSet<TaxPayerBankRequestDetail> TaxPayerBankRequestDetails { get; set; }
        public DbSet<IPGChargeCardDetail> IPGChargeCardDetails { get; set; }
        //public DbSet<IPGBillPaymentDetail> IPGBillPaymentDetails { get; set; }
        public DbSet<AsyncInquiry> AsyncInquiry { get; set; }
        public DbSet<AsyncInquiryDetail> AsyncInquiryDetail { get; set; }
        public DbSet<AsyncInquiryFile> AsyncInquiryFile { get; set; }
        public DbSet<DepositUsageTransaction> DepositUsageTransactions { get; set; }
        public DbSet<IPGTransferFromCardToAccountDetail> IPGTransferFromCardToAccountDetails { get; set; }
        public DbSet<IPGBillPaymentDetail> IPGBillPaymentDetails { get; set; }
        public DbSet<PodTransferMoneyTransactionExtraInfo> PodTransferMoneyExtraInfoTransactions { get; set; }
        public DbSet<CashInChequeTransaction> CashInChequeTransactions { get; set; }
        public DbSet<CashingChequeTransaction> CashingChequeTransactions { get; set; }
        public DbSet<PayFacilityTransaction> PayFacilityTransactions { get; set; }
        public DbSet<IssueInterestDocumentTransaction> IssueInterestDocumentTransactions { get; set; }
        public DbSet<BlockCreditTransaction> BlockCreditTransactions { get; set; }
        public DbSet<RejectSettlementTransaction> RejectSettlementTransactions { get; set; }
        public DbSet<PodSettlementIssueDocTransaction> PodSettlementIssueDocTransactions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string dbType =  _appsettings.GetSection("DbType").Value.ToSafeString().ToUpper();
            if (string.IsNullOrEmpty(dbType))
                dbType = _appsettings.GetSection("ConnectionStrings.DbType").Value.ToSafeString().ToUpper();

            switch (dbType)
            {
                case "ORACLE":
                    {
                        var commandTimeout = _appsettings.GetSection("CommandTimeout").Value.ToSafeInt();
                        OracleTransactionsContext.Configure(_cConnectionString, options, _loggerFactory, commandTimeout);
                        break;
                    }
                case "SQL":
                    {
                        ConfigureContext(_cConnectionString, options);
                        break;
                    }
                default:
                    throw new ApplicationException("Invalid DbType in Appsettings");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            string dbType =  _appsettings.GetSection("DbType").Value.ToSafeString().ToUpper();
            if (string.IsNullOrEmpty(dbType))
                dbType = _appsettings.GetSection("ConnectionStrings.DbType").Value.ToSafeString().ToUpper();

            switch (dbType)
            {
                case "ORACLE":
                    {
                        OracleTransactionsContext.ModelCreate(modelBuilder);
                        break;
                    }
                case "SQL":
                    {
                        CreateModel(modelBuilder);
                        break;
                    }
                default:
                    throw new ApplicationException("Invalid DbType in Appsettings");
            }

        }

        public static void ConfigureContext(string connectionString, DbContextOptionsBuilder options)
        {
            options
                .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
                .UseSqlServer(connectionString, x =>
                {
                    x.MigrationsHistoryTable("A0BtmMigrationsHistory", "dbo");
                }).UseLazyLoadingProxies(true);
        }

        public static void CreateModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("Transaction");

            modelBuilder.ApplyConfiguration(new ArdPaymentInvoiceConfiguration());
            modelBuilder.ApplyConfiguration(new ArdPaymentInvoiceItemConfiguration());
            modelBuilder.ApplyConfiguration(new ArdTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ArdTransactionItemConfiguration());
            modelBuilder.ApplyConfiguration(new AssuranceEditTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new AssuranceTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new AsyncRequestConfiguration());
            modelBuilder.ApplyConfiguration(new BcpTopupTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new BillChargeTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new BillPaymentTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new BtmExceptionPoolConfiguration());
            modelBuilder.ApplyConfiguration(new CancelTransferPayaTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ChargeCardTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ChargeTopupPaymentTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ChargingTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new CharityPaymentTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ChequeWithrawTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new CommissionTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new CreateToGrantLoanTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new CyberCardTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new DepositStateChangesTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new DirectChargingTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new EndpointRequestLogConfiguration());
            modelBuilder.ApplyConfiguration(new FailedReverseJobInfoConfiguration());
            modelBuilder.ApplyConfiguration(new FileTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new FinalizePublishPromissoryTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new FinalizePromissoryV3TransactionConfiguration());
            modelBuilder.ApplyConfiguration(new FinalizePromissoryHovitaV3TransactionConfiguration());
            modelBuilder.ApplyConfiguration(new GetFollowCdTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new GroupPaymentTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new HeartBeatConfiguration());
            modelBuilder.ApplyConfiguration(new InstallmentPaymentTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new IssueSecondaryCardConfiguration());
            modelBuilder.ApplyConfiguration(new IssueTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new NotificationConfiguration());
            modelBuilder.ApplyConfiguration(new NotificationStoryConfiguration());
            modelBuilder.ApplyConfiguration(new PayaTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new PayaSatnaAsyncTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new PaymentAndIssueThirdPartyInsuranceTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new PinChargePurchaseTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new PinChargeVoucherConfiguration());
            modelBuilder.ApplyConfiguration(new PodTransferMoneyTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new PolPaymentOrderTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ProxyReverseTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ReceivePodInstallmentTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ReverseJobInfoConfiguration());
            modelBuilder.ApplyConfiguration(new SatnaB2BTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new SatnaB2CTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new SatnaTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ScoreUsageConfiguration());
            modelBuilder.ApplyConfiguration(new ThirdPartyPaymentTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new TopUpTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionIdConfiguration());
            modelBuilder.ApplyConfiguration(new TransferCardTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new IssueTransactionDetailConfiguration());
            modelBuilder.ApplyConfiguration(new CurrencyExchangeTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new IPGTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new IPGCardInfoDetailConfiguration());
            modelBuilder.ApplyConfiguration(new IPGTransferCardDetailConfiguration());
            modelBuilder.ApplyConfiguration(new IPGInstallmentPaymentDetailConfiguration());
            modelBuilder.ApplyConfiguration(new IPGGetBalanceDetailConfiguration());
            modelBuilder.ApplyConfiguration(new IPGGetStatementDetailConfiguration());
            modelBuilder.ApplyConfiguration(new IPGGetAccountInformationDetailConfiguration());
            modelBuilder.ApplyConfiguration(new IPGBillPaymentDetailConfiguration());
            modelBuilder.ApplyConfiguration(new ChakadActivationTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new ChakadCustomerDetailConfiguration());
            modelBuilder.ApplyConfiguration(new ChakadChequeIssueConfiguration());
            modelBuilder.ApplyConfiguration(new WalletTransactionConfiguration());
            //modelBuilder.Entity<IPGTransaction>().ToTable(nameof(IPGTransactions), t => t.ExcludeFromMigrations());            
            modelBuilder.ApplyConfiguration(new CompleteSettlementConfiguration());
            modelBuilder.ApplyConfiguration(new PodIssueDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new TaxPayerBankRequestDetailConfiguration());
            modelBuilder.ApplyConfiguration(new TaxPayerBankRequestConfiguration());
            modelBuilder.ApplyConfiguration(new AsyncInquiryConfiguration());
            modelBuilder.ApplyConfiguration(new AsyncInquiryDetailConfiguration());
            modelBuilder.ApplyConfiguration(new AsyncInquiryFileConfiguration());
            modelBuilder.ApplyConfiguration(new DepositUsageTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new IPGTransferFromCardToAccountDetailConfiguration());
            modelBuilder.ApplyConfiguration(new PodTransferMoneyTransactionExtraInfoConfiguration());
            modelBuilder.ApplyConfiguration(new IPGChargeCardDetailConfiguration());
            modelBuilder.ApplyConfiguration(new TransactionTrackerConfiguration());
            modelBuilder.ApplyConfiguration(new CashInChequeConfiguration());
            modelBuilder.ApplyConfiguration(new PayFacilityConfiguration());
            modelBuilder.ApplyConfiguration(new CashingChequeConfiguration());
            modelBuilder.ApplyConfiguration(new IssueInterestDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new BlockCreditTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new RejectSettlementTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new PodSettlementIssueDocConfiguration());
        }

        public async Task<int> SaveChangesAsync()
        {
            //StaticLogger.Logger.Information($"SaveCaller.{new StackTrace()}");
            string dbType =  _appsettings.GetSection("DbType").Value.ToSafeString().ToUpper();
            if (dbType?.ToUpper() == "ORACLE")
            {
                //var commandTimeout = _configuration.GetValue<int>("CommandTimeout");
                //Database.SetCommandTimeout(TimeSpan.FromSeconds(commandTimeout));

                var transactionEntity = ChangeTracker.Entries<Transaction>().Where(t => t.State == EntityState.Added || t.State == EntityState.Modified);
                if (transactionEntity != null)
                    foreach (var item in transactionEntity)
                        item.Entity.RowVersion = BitConverter.GetBytes(DateTime.Now.Ticks);

                var heartBeatEntity = ChangeTracker.Entries<HeartBeat>().Where(c => c.State == EntityState.Added || c.State == EntityState.Modified);
                if (heartBeatEntity != null)
                    foreach (var item in heartBeatEntity)
                        item.Entity.RowVersion = BitConverter.GetBytes(DateTime.Now.Ticks);
            }
            var watcher = Stopwatch.StartNew();
            watcher.Start();
            var res = await base.SaveChangesAsync();
            watcher.Stop();

            StaticLogger.Logger.Information($"TrxSaveChange. elapsed: {watcher.ElapsedMilliseconds}.");
            return res;
        }
    }
}