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
using Mediator.Ex.Wallet.TransferComplete.Calculate.Models;
using Mediator.Ex.Wallet.TransferComplete.Calculate.Shares;

namespace Mediator.Ex.Wallet.TransferComplete.Calculate
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var transferPrepareInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.TransferPrepareMediatorName}").JsonDeserialize<TransferPrepareInputRequest>();

                if (transferPrepareInputRequest is null)
                    throw new MediatorException("TransferPrepareIsNull", (int)RsCodeType.UnknownError);

                if (!transferPrepareInputRequest.IsSuccess)
                    throw new MediatorException("TransferPreparIsUnsuccess", (int)RsCodeType.UnknownError);

                if (transferPrepareInputRequest.ResultData is null || string.IsNullOrWhiteSpace(transferPrepareInputRequest.ResultData.RequestNo))
                    throw new MediatorException("TransferPrepareResultIsNull", (int)RsCodeType.UnknownError);

                var transferRegisterInputRequest = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Response}-{MediatorConst.TransferRegisterMediatorName}").JsonDeserialize<TransferRegisterInputRequest>();

                if (transferRegisterInputRequest is null)
                    throw new MediatorException("TransferRegisterResultIsNull", (int)RsCodeType.UnknownError);

                if (!transferRegisterInputRequest.IsSuccess)
                    throw new MediatorException("TransferRegisterIsUnsuccess", (int)RsCodeType.UnknownError);


                var outputRequest = OutputRequest.Create(inputRequest, transferPrepareInputRequest.ResultData.RequestNo);

                dispatcherMessage.IsPreMediationStep = true;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SetExtraValue($"{MediatorConst.Request}-{MediatorConst.TransferCompleteMediatorName}", outputRequest.ToSafeJson());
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
