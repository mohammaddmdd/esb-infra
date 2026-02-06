using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Polly;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Core.BatchTransferPaya.Models;
using Mediator.Core.BatchTransferPaya.Helpers;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.Core.BatchTransferPaya
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                await CommonHelper.DecodeFileContent(dispatcherMessage, requestItem);

                var transactionModel = await CommonHelper.AddTransaction(dispatcherMessage, requestItem);

                await OutputRequestModel.GenerateRequestModel(dispatcherMessage, requestItem, transactionModel.RequestTransactionId);

                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post; 
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }

        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic deserializedResult = null;
                Message message;

                await Policy<dynamic>
               .Handle<InvalidOperationException>()
               .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
               .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ACHCreditTransferRegistrationVO>());

                if (deserializedResult is ACHCreditTransferRegistrationVO result)
                {
                    message = await requestManager.GetThirdPartyResultMessages("Core", result.RsCode);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, result);
                        await CommonHelper.CompeleteTransaction(dispatcherMessage, message, result.RsCode, result);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(result.ErrorMessage) ? message.FaMessage : result.ErrorMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        await CommonHelper.CompeleteTransaction(dispatcherMessage, message, result.RsCode, null);
                    }
                }
                else
                {
                    var generalResult = deserializedResult as GeneralVO;
                    message = await requestManager.GetThirdPartyResultMessages("Core", generalResult.rsCode);
                    message.FaMessage = string.IsNullOrEmpty(generalResult.errorMessage) ? message.FaMessage : generalResult.errorMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    await CommonHelper.CompeleteTransaction(dispatcherMessage, message, generalResult.rsCode, null);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                await CommonHelper.CompeleteTransaction(dispatcherMessage, message, null, null);
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
