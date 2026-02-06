using System;
using System.Threading.Tasks;
using Mediator.Cms.InquiryMaknaCustomer.Models;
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

namespace Mediator.Cms.InquiryMaknaCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(dispatcherMessage, request);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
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
            dynamic result = null;

            await Policy<dynamic>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async (cancellationToken) => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>())
                .ExecuteAsync(async () => result = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

            try
            {
                if (result is ResponseModel response)
                {
                    if (response.RsCode.ToLower() == "success")
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);
                    }
                    else
                    {
                        var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                        message.FaMessage = response.Message;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var responseVo = result as ResponseVO;
                    var message = await requestManager.GetMessageWithCmsResponse(responseVo.RsCode, responseVo.InputData);
                    message.FaMessage = responseVo.Message;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }

            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
