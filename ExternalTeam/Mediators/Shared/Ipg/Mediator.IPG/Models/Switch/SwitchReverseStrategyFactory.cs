using System;
using Fanap.IPG.Common;
using System.Collections.Generic;
using IPG.Gateway.SwitchMessages;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.Models.Switch
{
    public class SwitchReverseStrategyFactory
    {
        private Lazy<Dictionary<TransactionKind, Lazy<ReverseMessage>>> _reverseMessages;
        private readonly ILogger _logger;
        private readonly DispatcherMessage _dispatcherMessage;
        private readonly IRequestManager _requestManager;
        private readonly IBackendCacheService _cacheService;

        public SwitchReverseStrategyFactory(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            _reverseMessages = new Lazy<Dictionary<TransactionKind, Lazy<ReverseMessage>>>(() => LoadReverseMessage());
            _logger = logger;
            _dispatcherMessage = dispatcherMessage;
            _requestManager = requestManager;
            _cacheService = cacheService;
        }

        public Dictionary<TransactionKind, Lazy<ReverseMessage>> LoadReverseMessage()
        {
            var reverseMessages = new Dictionary<TransactionKind, Lazy<ReverseMessage>>
            {
                { TransactionKind.AccountInformation, new Lazy<ReverseMessage>(() => new AccountInformationReverse(_dispatcherMessage,_logger))},
                { TransactionKind.BillPayment, new Lazy<ReverseMessage>(() => new BillPaymentReverse(_dispatcherMessage,_logger))},
                { TransactionKind.CardInformation, new Lazy<ReverseMessage>(() => new CardInformationReverse(_dispatcherMessage,_logger))},
                { TransactionKind.ChangePin, new Lazy<ReverseMessage>(() => new PINChangeReverse(_dispatcherMessage,_logger))},
                { TransactionKind.ChargeCard, new Lazy<ReverseMessage>(() => new ChargeCardReverse(_dispatcherMessage,_logger))},
                { TransactionKind.EPayment, new Lazy<ReverseMessage>(() => new EPaymentReverse(_dispatcherMessage,_logger))},
                { TransactionKind.GetBalance, new Lazy<ReverseMessage>(() => new GetBalanceReverse(_dispatcherMessage,_logger))},
                { TransactionKind.GetStatement, new Lazy<ReverseMessage>(() => new GetStatementReverse(_dispatcherMessage,_logger))},
                { TransactionKind.GetSubAccount, new Lazy<ReverseMessage>(() => new GetSubAccountReverse(_dispatcherMessage,_logger))},                
                { TransactionKind.OnlineBillPayment, new Lazy<ReverseMessage>(() => new OnlineBillReverse(_dispatcherMessage,_logger))},
                { TransactionKind.OnlineBillTracking, new Lazy<ReverseMessage>(() => new OnlineBillTrackingReverse(_dispatcherMessage,_logger))},
                { TransactionKind.PayOrder, new Lazy<ReverseMessage>(() => new PayOrderReverse(_dispatcherMessage,_logger))},
                { TransactionKind.PrepareOnlineBill, new Lazy<ReverseMessage>(() => new PrepareOnlineBillReverse(_dispatcherMessage,_logger))},
                { TransactionKind.Refund, new Lazy<ReverseMessage>(() => new RefundReverse(_dispatcherMessage,_logger))},
                { TransactionKind.ThirdPartyPayment, new Lazy<ReverseMessage>(() => new ThirdPartyPaymentReverse(_dispatcherMessage,_logger))},
                { TransactionKind.TransferToAccount, new Lazy<ReverseMessage>(() => new TransferToAccountReverse(_dispatcherMessage,_logger))},
                { TransactionKind.TransferCardToIban, new Lazy<ReverseMessage>(() => new TransferToAccountReverse(MessageCode.TransferCardToIbanReverse,_dispatcherMessage,_logger))},
                { TransactionKind.CardAuthenticate, new Lazy<ReverseMessage>(() => new CardAuthenticateReverse(_dispatcherMessage,_logger))},           
                { TransactionKind.IPGInstallmentPayment, new Lazy<ReverseMessage>(() => new InstallmentPaymentReverse(_dispatcherMessage,_logger))}            
            };

            return reverseMessages;
        }

        public ReverseMessage Create(TransactionKind Kind)
        {
            _reverseMessages.Value.TryGetValue(Kind, out var result);
            return result.Value;
        }
    }
}
