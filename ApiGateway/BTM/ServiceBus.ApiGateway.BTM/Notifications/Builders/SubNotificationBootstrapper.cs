using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Notifications.Jobs;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.AsyncRequest;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadActivation;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithCgwRegister;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithCoreRegister;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithPodRegister;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.FinalizePromissory;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.GhavaminInstallmentPayment;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Hovita.PromissoryFinalizeV3;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.HubTransferVerifyAcquirer;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.IranNaraChequebookInfoFile;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.KowsarInstallmentPayment;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.OpenIncapableDeposit;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Paya;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PayaFromBranch;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PaymentAndIssueThirdPartyInsurance;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PromissoryFinalizeV3;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ReceiveInstallmentOffline;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Satna;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.SatnaB2C;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.TashilatInstallmentPaymentCard;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Decharge;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Purchase;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Transfer;

namespace ServiceBus.ApiGateway.BTM.Notifications.Builders
{
    public class SubNotificationBootstrapper
    {
        private static NotificationTypeMapper _mapper;

        public static void BuildAndWireup(IServiceCollection services, SubNotificationContainer container)
        {
            WireupMapper(services);
            PayaBootstrapper.Wireup(services, _mapper, container);
            SatnaBootstrapper.Wireup(services, _mapper, container);
            SatnaB2CBootstrapper.Wireup(services, _mapper, container);
            IranNaraChequebookInfoFileBootstrapper.Wireup(services, _mapper, container);
            TashilatInstallmentPaymentCardBootstrapper.Wireup(services, _mapper, container);
            HubTransferVerifyAcquirerBootstrapper.Wireup(services, _mapper, container);
            AsyncRequestBootstrapper.Wireup(services, _mapper, container);
            KowsarInstallmentPaymentBootstrapper.Wireup(services, _mapper, container);
            GhavaminInstallmentPaymentBootstrapper.Wireup(services, _mapper, container);
            FinalizePromissoryBootstrapper.Wireup(services, _mapper, container);
            PaymentAndIssueThirdPartyInsuranceBootstrapper.Wireup(services, _mapper, container);
            ChakadActivationBootstrapper.Wireup(services, _mapper, container);
            ChakadChequeIssueBootstrapper.Wireup(services, _mapper, container);
            DechargeBootstrapper.Wireup(services, _mapper, container);
            PurchaseBootstrapper.Wireup(services, _mapper, container);
            TransferWalletBootstrapper.Wireup(services, _mapper, container);
            ChequeIssueWithCoreRegisterBootstrapper.Wireup(services, _mapper, container);
            PromissoryFinalizeBootstrapper.Wireup(services, _mapper, container);
            HovitaPromissoryFinalizeV3Bootstrapper.Wireup(services, _mapper, container);
            ChequeIssueWithPodRegisterBootstrapper.Wireup(services, _mapper, container);
            ChequeIssueWithCgwRegisterBootstrapper.Wireup(services, _mapper, container);
            ReceiveInstallmentOfflineBootstraper.Wireup(services, _mapper, container);
            OpenIncapableDepositBootstraper.Wireup(services, _mapper, container);
            PayaFromBranchBootstrapper.Wireup(services, _mapper, container);
        }

        private static void WireupMapper(IServiceCollection services)
        {
            var sp = services.BuildServiceProvider();
            var logger = sp.GetService<ILogger<NotificationTypeMapper>>();
            _mapper = new NotificationTypeMapper(logger);
            services.AddSingleton<INotificationTypeMapper>(_ => { return _mapper; });
            services.AddSingleton<INotificationTypeQueueFinder>(_ => { return _mapper; });
        }
    }
}
