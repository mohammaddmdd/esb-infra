using Mediator.Cms.RequestAndIssueSecondaryCard.Helpers;
using Mediator.Cms.RequestAndIssueSecondaryCard.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Cms.RequestAndIssueSecondaryCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                if (CommonHelper.IsBadRequest(requestItem, out string paramName))
                    throw new MediatorException("Invalid input", 1038, new List<ErrorItem> { new ErrorItem { Code = 2941, ParamName = paramName, ParamPath = paramName } });

                dispatcherMessage.Irreversible = true;

                await CommonHelper.AddTransaction(dispatcherMessage, requestItem);

                await OutputRequestModel.GenerateRequestModel(dispatcherMessage, requestManager, requestItem);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
            dynamic deserializedResult = null;
            await Policy<dynamic>
            .Handle<InvalidOperationException>()
            .FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
            .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<EmbossFileResponseVO>());

            try
            {
                if (deserializedResult is EmbossFileResponseVO response)
                {
                    var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);

                        await CommonHelper.CompeleteTransaction(dispatcherMessage, message, response);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(response.Message) ? message.FaMessage : response.Message;

                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);

                        await CommonHelper.CompeleteTransaction(dispatcherMessage, message);
                    }
                }
                else
                {
                    var model = deserializedResult as ResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(model.RsCode, model.InputData);

                    message.FaMessage = string.IsNullOrEmpty(model.Message) ? message.FaMessage : model.Message;

                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);

                    await CommonHelper.CompeleteTransaction(dispatcherMessage, message);
                }
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                await CommonHelper.CompeleteTransaction(dispatcherMessage, message);
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("ExInOutflow", 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
