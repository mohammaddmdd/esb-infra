using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Ex.Wallet.Purchase.Order.Models;
using Mediator.Ex.Wallet.Purchase.Order.Shares;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Wallet.Purchase.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var walletHostKey = dispatcherMessage.ApiOptions[MediatorConst.WalletHostKey];               
                inputRequest.Validate(walletHostKey);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue(MediatorConst.NationalId, inputRequest.NationalCode);
                dispatcherMessage.SetExtraValue(MediatorConst.WalletAccountNumber, inputRequest.PersonalWalletAccountNo);
                dispatcherMessage.SetExtraValue(MediatorConst.Amount, inputRequest.Amount.ToSafeString());
                dispatcherMessage.SetExtraValue(MediatorConst.Description, inputRequest.Description);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}