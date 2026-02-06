using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Collections.Generic;
using Polly;
using Mediator.Cms.InquiryCreditCard.Models;

namespace Mediator.Cms.InquiryCreditCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                ValidateCardAccountGroupCode(requestItem);
                var mediatorOptions = dispatcherMessage.ApiOptions;

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                       {"serviceName", "inquiryCardAccountRequest"},
                       {"userName", mediatorOptions["CMSHttpUsername"]},
                       {"password", mediatorOptions["CMSHttpPassword"]},
                       {"customerNumber", requestItem.CustomerNumber},
                       {"cardAccountGroupCode", requestItem.CardAccountGroupCode}
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                IResult serializedResult = null;
                await Policy<IResult>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseModel>())
                 .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SuccessResponseModel>());

                var message = await requestManager.GetMessageWithCmsResponse(serializedResult.RsCode, serializedResult.InputData);

                if (serializedResult is SuccessResponseModel responseModel)
                {
                    if (message.RsCode == 1)
                        dispatcherMessage.EndPointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel);
                    else
                    {
                        if ((responseModel.InputData.ToLower() == "customernumber" && responseModel.RsCode.ToLower() == "invalidinputdata") ||
                            (responseModel.InputData.ToLower() == "general" && responseModel.RsCode.ToLower() == "businessexception"))
                            message.RsCode = 0;

                        message.FaMessage = !string.IsNullOrEmpty(responseModel.Message) ? responseModel.Message : message.FaMessage;
                        dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                    }
                }
                else
                {
                    var failedResult = serializedResult as FailedResponseModel;
                    if ((failedResult.InputData.ToLower() == "customernumber" && failedResult.RsCode.ToLower() == "invalidinputdata") ||
                        (failedResult.InputData.ToLower() == "general" && failedResult.RsCode.ToLower() == "businessexception"))
                        message.RsCode = 0;
                    message.FaMessage = !string.IsNullOrEmpty(failedResult.Message) ? failedResult.Message : message.FaMessage;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void ValidateCardAccountGroupCode(RequestModel requestItem)
        {
            if (string.IsNullOrWhiteSpace(requestItem.CardAccountGroupCode) && string.IsNullOrWhiteSpace(requestItem.CardAccountGrupCode))
                throw new MediatorException("", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = "CardAccountGroupCode" } });
            if (string.IsNullOrWhiteSpace(requestItem.CardAccountGroupCode))
                requestItem.CardAccountGroupCode = requestItem.CardAccountGrupCode;
        }
    }
}
