using Mediator.In.Core.SelfCallCompleteSettlement.Helpers;
using Mediator.In.Core.SelfCallCompleteSettlement.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.In.Core.SelfCallCompleteSettlement
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var sourceDepositNumber = dispatcherMessage.GetExtraValue<string>("depositNumber");
                var sourceIban = dispatcherMessage.GetExtraValue<string>("iban");
                var senderReturnDepositNumber = dispatcherMessage.GetExtraValue<string>("senderReturnDepositNumber");
                var currency = dispatcherMessage.GetExtraValue<string>("currency");
                if (string.IsNullOrWhiteSpace(currency))
                {
                    currency = "IRR";
                }
                var podToken = dispatcherMessage.RequestHeaders.Where(requestHeader => requestHeader.Key.Contains("BusinessToken", StringComparison.OrdinalIgnoreCase)).AnyNotNull() ? dispatcherMessage.RequestHeaders["BusinessToken"].FirstOrDefault() : null;
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequestModel, sourceDepositNumber, sourceIban, senderReturnDepositNumber, currency,podToken);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                var message = await requestManager.GetResultMessageByRsCode(responseModel.RsCode);
                dispatcherMessage.EndPointResponse = SuccessResultModel.Create(message, responseModel);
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