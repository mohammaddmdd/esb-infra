using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.In.Core.BlockDepositWithdraw.Start.Models;
using Mediator.In.Core.BlockDepositWithdraw.Start.Helper;

namespace Mediator.In.Core.BlockDepositWithdraw.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                bool isNewDepositBlockStructureEnable = dispatcherMessage.ApiOptions["InCoreIsNewDepositBlockStructureEnable"].ToSafeBool();

                if (!isNewDepositBlockStructureEnable)
                {
                    if (dispatcherMessage.StaticValues["In-Core-BlockTypeCode"].ToSafeString() == "depositBlockType")
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BlockDeposit");
                    else if (dispatcherMessage.StaticValues["In-Core-BlockTypeCode"].ToSafeString() == "withdrawBlockType")
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.BlockWithdraw");
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResultModel>();

                if (deserializedResult.IsSuccess && !string.IsNullOrEmpty(deserializedResult.Iban))
                {
                    var iban = deserializedResult.Iban;
                    var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                    await Validator.CheckTransactionId(dispatcherMessage, requestManager, inputRequestModel);
                    OutputRequest outputRequest = OutputRequest.Create(dispatcherMessage, inputRequestModel, iban);
                    dispatcherMessage.SetExtraValue("REQUEST-MEDIATOR.IN.CORE.BLOCKDEPOSITWITHOUTAMOUNTPHOENIX", outputRequest.ToSafeJson());
                    dispatcherMessage.FlowState = true;
                }
                else
                {
                    dispatcherMessage.EndPointResponse = ResultModel.CreateUnSuccess(deserializedResult);
                    dispatcherMessage.FlowState = false;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}


