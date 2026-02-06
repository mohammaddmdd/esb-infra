using Mediator.IPG.Shareds;
using Microsoft.Extensions.Logging;
using Mediator.IPG.Models.Interfaces;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.Models.Switch
{
    public class SwitchStrategyFactory
    {
        private Lazy<Dictionary<IpgAction, Lazy<ISwitchActionStrategy>>> _actions;
        private readonly DispatcherMessage _dispatcherMessage;
        private readonly IBackendCacheService _cacheService;
        private readonly IRequestManager _requestManager;
        private readonly ILogger _logger;

        public SwitchStrategyFactory(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            _actions = new Lazy<Dictionary<IpgAction, Lazy<ISwitchActionStrategy>>>(() => LoadActions());
            _logger = logger;
            _dispatcherMessage = dispatcherMessage;
            _requestManager = requestManager;
            _cacheService = cacheService;
        }

        public Dictionary<IpgAction, Lazy<ISwitchActionStrategy>> LoadActions()
        {
            var actions = new Dictionary<IpgAction, Lazy<ISwitchActionStrategy>>
            {
                { IpgAction.GetCardInformationSwitch, new Lazy<ISwitchActionStrategy>(() => new GetCardInformationSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.TransferToCardSwitch, new Lazy<ISwitchActionStrategy>(() => new TransferCardToCardSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.InstallmentPaymentSwitch, new Lazy<ISwitchActionStrategy>(() => new InstallmentPaymentSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.ReverseSwitch, new Lazy<ISwitchActionStrategy>(() => new ReverseSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.InstallmentPaymentConfirmationSwitch, new Lazy<ISwitchActionStrategy>(() => new InstallmentPaymentConfirmationSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.PinCardAuthenticateSwitch, new Lazy<ISwitchActionStrategy>(() => new PinCardAuthenticateSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },               
                { IpgAction.GetBalanceSwitch, new Lazy<ISwitchActionStrategy>(() => new GetBalanceSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.GetAccountInformationSwitch, new Lazy<ISwitchActionStrategy>(() => new GetAccountInformationSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.TransferFromCardToAccountSwitch, new Lazy<ISwitchActionStrategy>(() => new TransferFromCardToAccountSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.GetStatementSwitch, new Lazy<ISwitchActionStrategy>(() => new GetStatementSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.BillPaymentSwitch, new Lazy<ISwitchActionStrategy>(() => new BillPaymentSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },              
                { IpgAction.ChargeCardSwitch, new Lazy<ISwitchActionStrategy>(() => new ChargeCardSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) },
                { IpgAction.CardAuthenticateSwitch, new Lazy<ISwitchActionStrategy>(() => new CardAuthenticateSwitch(_dispatcherMessage, _logger, _requestManager, _cacheService)) }
            };
            return actions;
        }

        public ISwitchActionStrategy Create(IpgAction action)
        {
            _actions.Value.TryGetValue(action, out var result);
            return result.Value;
        }
    }
}
