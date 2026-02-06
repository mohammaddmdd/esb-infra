using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Chakad;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.Ipg;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts.OracleConfiguration.TaxPayer;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using BTM.Domain.OpeningLongTermDepositTransactions;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;

public class OracleTransactionsContext : DbContext
{
    private readonly string _connectionString;

    public OracleTransactionsContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ModelCreate(modelBuilder);
    }
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        Configure(_connectionString, options, null);
    }
    public static void Configure(string ConnectionString, DbContextOptionsBuilder DbContextOptionsBuilder, ILoggerFactory loggerFactory, int commandTimeout = 60)
    {
        DbContextOptionsBuilder
            .ConfigureWarnings(warnings => warnings.Ignore(CoreEventId.NavigationBaseIncludeIgnored))
            .UseOracle(ConnectionString,
            options => {
                options.CommandTimeout(commandTimeout);
                options.MigrationsHistoryTable("A0BTMMIGRATIONSHISTORY", "TRANSACTION");
                options.UseOracleSQLCompatibility(OracleSQLCompatibility.DatabaseVersion19);
            }
            ).UseUpperCaseNamingConvention()
             //.UseLoggerFactory(loggerFactory)
             .UseLazyLoadingProxies(true);
    }

    public static void ModelCreate(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("TRANSACTION");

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
        modelBuilder.ApplyConfiguration(new CompleteSettlementConfiguration());
        modelBuilder.ApplyConfiguration(new IPGTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new IPGCardInfoDetailConfiguration());
        modelBuilder.ApplyConfiguration(new IPGTransferCardDetailConfiguration());
        modelBuilder.ApplyConfiguration(new IPGInstallmentPaymentDetailConfiguration());
        modelBuilder.ApplyConfiguration(new IPGBillPaymentDetailConfiguration());
        modelBuilder.ApplyConfiguration(new WalletTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new ChakadActivationConfiguration());
        modelBuilder.ApplyConfiguration(new ChakadCustomerDetailConfiguration());
        modelBuilder.ApplyConfiguration(new ChakadChequeIssueConfiguration());
        modelBuilder.ApplyConfiguration(new PodIssueDocumentConfiguration());
        modelBuilder.ApplyConfiguration(new TaxPayerBankRequestConfiguration());
        modelBuilder.ApplyConfiguration(new TaxPayerBankRequestDetailConfiguration());
        modelBuilder.ApplyConfiguration(new PayaSatnaAsyncTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new IPGChargeCardDetailConfiguration());
        modelBuilder.ApplyConfiguration(new IPGGetBalanceDetailConfiguration());
        modelBuilder.ApplyConfiguration(new IPGGetStatementDetailConfiguration());
        modelBuilder.ApplyConfiguration(new IPGGetAccountInformationConfiguration());
        //modelBuilder.ApplyConfiguration(new SameSessionTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new PayaSatnaAsyncTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new AsyncInquiryConfiguration());
        modelBuilder.ApplyConfiguration(new AsyncInquiryDetailConfiguration());
        modelBuilder.ApplyConfiguration(new AsyncInquiryFileConfiguration());
        modelBuilder.ApplyConfiguration(new DepositUsageTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new IPGTransferFromCardToAccountDetailConfiguration());
        modelBuilder.ApplyConfiguration(new PodTransferMoneyTransactionExtraInfoConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionTrackerConfiguration());
        modelBuilder.ApplyConfiguration(new CashInChequeConfiguration());
        modelBuilder.ApplyConfiguration(new PayFacilityConfiguration());
        modelBuilder.ApplyConfiguration(new CashingChequeConfiguration());
        modelBuilder.ApplyConfiguration(new OpeningLongTermDepositConfiguration());
        modelBuilder.ApplyConfiguration(new IssueInterestDocumentConfiguration());
        modelBuilder.ApplyConfiguration(new BlockCreditTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new RejectSettlementTransactionConfiguration());
        modelBuilder.ApplyConfiguration(new PodSettlementIssueDocConfiguration());
    }
}