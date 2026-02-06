using Mediator.Cms.EnableCard.Models;
using Mediator.Cms.EnableCard.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Cms.EnableCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            { 
            var requestContent = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes);
            var model = requestContent.JsonDeserialize<InputRequestModel>();
            
            var username = dispatcherMessage.ApiOptions[Consts.Username];
            var password = dispatcherMessage.ApiOptions[Consts.Password];
            dispatcherMessage.EndPointModel.QueryStrings = OutputRequestModel.Create(model, username, password);

            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = Consts.ContentType;
            }
            catch (MediatorException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowMediatorExc", ex);
                throw new MediatorException("InFlowMediatorExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>();
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);

                if (message.RsCode != 1 && !string.IsNullOrEmpty(responseModel.Message))
                    message.FaMessage = responseModel.Message;
                dispatcherMessage.EndPointResponse = ResultModel.CreateResult(message);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
