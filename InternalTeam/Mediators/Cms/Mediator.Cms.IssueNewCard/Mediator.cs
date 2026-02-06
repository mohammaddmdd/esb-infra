using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Text;
using Polly;
using System;
using System.Linq;
using Mediator.Cms.IssueNewCard.Helper;
using Mediator.Cms.IssueNewCard.Models;
using Mediator.Cms.IssueNewCard.Shared;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Cms.IssueNewCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes).JsonDeserialize<InputRequestModel>();

                await Validators.RequestValidation(dispatcherMessage,requestManager, model);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(
                                                          await requestManager.GetClientByIdAsync(dispatcherMessage.ClientId),
                                                          model,
                                                          dispatcherMessage.ApiOptions[Consts.CMSUsername],
                                                          dispatcherMessage.ApiOptions[Consts.CMSPassword]
                                                          );
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = Consts.ContentType;
            }
            catch (MediatorException exception)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("UnhandeledInflowExc", ex);
                throw new MediatorException("UnhandeledInflowExc", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                dynamic serializedResult = null;

                await Policy<dynamic>
                 .Handle<InvalidOperationException>()
                 .FallbackAsync(async (cancellationToken) => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
                 .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<EmbossFileResponseVO>());

                if (serializedResult is EmbossFileResponseVO responseModel)
                {
                    var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

                    if (message.RsCode == 1)
                    {
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message, responseModel);
                    }
                    else
                    {
                        message.FaMessage = string.IsNullOrEmpty(responseModel.Message) ? message.FaMessage : responseModel.Message;
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                }
                else
                {
                    var failedResponseModel = serializedResult as ResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(failedResponseModel.RsCode, failedResponseModel.InputData);
                    message.FaMessage = string.IsNullOrEmpty(failedResponseModel.Message) ? message.FaMessage : failedResponseModel.Message;
                    dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("UnhandeledOutFlowExc", ex);
                throw new MediatorException("UnhandeledOutFlowExc", 0);
            }
        }
    }
}
