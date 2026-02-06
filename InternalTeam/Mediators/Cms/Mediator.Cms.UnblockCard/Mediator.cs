using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Linq;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Text;
using Mediator.Cms.UnblockCard.Models;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Cms.UnblockCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {

                var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
                var model = requestContent.JsonDeserialize<InputRequestModel>();

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.CreateRequest(dispatcherMessage, model);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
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
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>();
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

                if (responseModel.RsCode.ToLower() == "success")
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                else
                {
                    message.FaMessage = string.IsNullOrEmpty(responseModel.Message) ? message.FaMessage : responseModel.Message;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException",0);
            }
        }
    }
}
