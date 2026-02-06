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
using Mediator.Ex.Wallet.RegisterDeCharge.Calculate.Models;
using Mediator.Ex.Wallet.RegisterDeCharge.Calculate.Shares;

namespace Mediator.Ex.Wallet.RegisterDeCharge.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                
                var prepareDeChargeInputRequest = dispatcherMessage.GetExtraValue<string>($"{WalletConst.Response}-{WalletConst.PrepareDeChargeMediatorName}").JsonDeserialize<PrepareDeChargeInputRequest>();                
                if (prepareDeChargeInputRequest is null)
                    throw new MediatorException("PrepareDeChargeIsNull", (int)RsCodeType.UnknownError);

                if (!prepareDeChargeInputRequest.IsSuccess)
                    throw new MediatorException("PrepareDeChargeIsUnsuccess", (int)RsCodeType.UnknownError);

                if (prepareDeChargeInputRequest?.ResultData is null || string.IsNullOrWhiteSpace(prepareDeChargeInputRequest.ResultData.RequestNo))
                    throw new MediatorException("PrepareDeChargeResultDataIsNull", (int)RsCodeType.UnknownError);

                var outputRequest = OutputRequest.Set(inputRequest, prepareDeChargeInputRequest.ResultData.RequestNo);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = WalletConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{WalletConst.Request}-{WalletConst.RegisterDeChargeMediatorName}", outputRequest.ToSafeJson());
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
