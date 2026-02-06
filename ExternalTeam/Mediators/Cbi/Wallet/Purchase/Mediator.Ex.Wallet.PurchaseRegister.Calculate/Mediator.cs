using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Wallet.PurchaseRegister.Calculate.Models;
using Mediator.Ex.Wallet.PurchaseRegister.Calculate.Shares;

namespace Mediator.Ex.Wallet.PurchaseRegister.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var purchasePrepareInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.PurchasePrepareMediatorName}").JsonDeserialize<PurchasePrepareInputRequest>();

                if (purchasePrepareInputRequest is null)
                    throw new MediatorException("PurchasePrepareIsNull", (int)RsCodeType.UnknownError);

                if (!purchasePrepareInputRequest.IsSuccess)
                    throw new MediatorException("PurchasePreparIsUnsuccess", (int)RsCodeType.UnknownError);

                if (purchasePrepareInputRequest.ResultData is null || string.IsNullOrWhiteSpace(purchasePrepareInputRequest.ResultData.RequestNo))
                    throw new MediatorException("PurchasePrepareResultDataIsNull", (int)RsCodeType.UnknownError);


                var outputRequest = OutputRequest.Create(inputRequest, purchasePrepareInputRequest.ResultData.RequestNo);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.PurchaseRegisterMediatorName}", outputRequest.ToSafeJson());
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
