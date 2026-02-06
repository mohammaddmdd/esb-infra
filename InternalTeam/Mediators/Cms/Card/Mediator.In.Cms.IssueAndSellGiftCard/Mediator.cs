using Mediator.In.Cms.IssueAndSellGiftCard.Helpers;
using Mediator.In.Cms.IssueAndSellGiftCard.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Cms.IssueAndSellGiftCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                await Validator.ValidateTransactionIdFormat(dispatcherMessage, requestManager, inputRequestModel.TransactionId);
                var publicKey = await Generator.CreatePublicKeyAsync(dispatcherMessage, requestManager);
                OutputRequestModel.Create(dispatcherMessage, inputRequestModel, publicKey);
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
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    throw new MediatorException("Response of endpoint is null or empty.", 0);
                }
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                if (responseModel.ServiceRsCode == 1)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("CMS", responseModel.ServiceRsCode.ToSafeString());
                    if (!string.IsNullOrEmpty(responseModel.Message))
                    {
                        message.FaMessage = responseModel.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}