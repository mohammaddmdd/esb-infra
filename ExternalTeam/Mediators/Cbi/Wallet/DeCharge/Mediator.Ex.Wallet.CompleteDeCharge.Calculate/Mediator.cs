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
using Mediator.Ex.Wallet.CompleteDeCharge.Calculate.Models;
using Mediator.Ex.Wallet.CompleteDeCharge.Calculate.Shares;

namespace Mediator.Ex.Wallet.CompleteDeCharge.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var registerDechargeInputRequest = dispatcherMessage.GetExtraValue<string>($"{WalletConst.Response}-{WalletConst.RegisterDeChargeMediatorName}").JsonDeserialize<RegisterDechargeInputRequest>();
                if (registerDechargeInputRequest is null)
                    throw new MediatorException("RegisterDechargeIsNull", (int)RsCodeType.UnknownError);

                if (!registerDechargeInputRequest.IsSuccess)
                    throw new MediatorException("RegisterDechargeIsUnsuccess", (int)RsCodeType.UnknownError);

                var prepareDechargeInputRequest = dispatcherMessage.GetExtraValue<string>($"{WalletConst.Response}-{WalletConst.PrepareDeChargeMediatorName}").JsonDeserialize<PrepareDechargeInputRequest>();
                if (prepareDechargeInputRequest is null)
                    throw new MediatorException("PrepareDechargeIsNull", (int)RsCodeType.UnknownError);

                if (!prepareDechargeInputRequest.IsSuccess)
                    throw new MediatorException("PrepareDechargeIsUnsuccess", (int)RsCodeType.UnknownError);
                
                if (prepareDechargeInputRequest?.ResultData is null || string.IsNullOrWhiteSpace(prepareDechargeInputRequest.ResultData.RequestNo))
                    throw new MediatorException("PrepareDechargeResultDataIsNull", (int)RsCodeType.UnknownError);

                var outputRequest = OutputRequest.Set(inputRequest, prepareDechargeInputRequest.ResultData.RequestNo);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = WalletConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{WalletConst.Request}-{WalletConst.CompleteDeChargeMediatorName}", outputRequest.ToSafeJson());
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
