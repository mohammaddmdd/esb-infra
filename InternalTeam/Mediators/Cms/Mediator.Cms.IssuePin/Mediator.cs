using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Polly;
using System;
using Mediator.Cms.IssuePin.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Cms.IssuePin.Shared;
using Mediator.Cms.IssuePin.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Cms.IssuePin
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.InputValidation(inputRequestModel);
                dispatcherMessage.EndPointModel.QueryStrings = await OutputRequestModel.CreateAsync(dispatcherMessage, requestManager, inputRequestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = Consts.OutputContentType;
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
                dynamic deserializedResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async (cancellationToken) => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<FailedResponseModel>())
                    .ExecuteAsync(async () => deserializedResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<SuccessResponseModel>());

                if (deserializedResponse is SuccessResponseModel successResponseModel)
                {
                    var message = await requestManager.GetMessageWithCmsResponse(successResponseModel.RsCode, successResponseModel.InputData);

                    if (successResponseModel.RsCode.ToLower() == "success")
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, successResponseModel);
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(successResponseModel.Message))
                        {
                            message.FaMessage = successResponseModel.Message;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var failedResponseModel = deserializedResponse as FailedResponseModel;
                    var message = await requestManager.GetMessageWithCmsResponse(failedResponseModel.RsCode, failedResponseModel.InputData);
                    if (!string.IsNullOrEmpty(failedResponseModel.Message))
                    {
                        message.FaMessage = failedResponseModel.Message;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = Consts.ResultContentType;
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
