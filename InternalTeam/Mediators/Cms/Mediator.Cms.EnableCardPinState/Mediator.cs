using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MBSModels;

namespace Mediator.Cms.EnableCardPinState
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var options = dispatcherMessage.ApiOptions;
               
                var userName = options["CMSHttpUsername"];
                var password = options["CMSHttpPassword"];
              
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"serviceName","enableCardPinState"},
                    {"userName",userName},
                    {"password",password},
                    {"cardPAN", requestItem.CardPAN},
                    {"pinType", requestItem.PinType.ToString()},
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseVO>();
                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                if (message.RsCode == 1)
                    dispatcherMessage.EndPointResponse = SetResponse(true, message.RsCode, message.FaMessage);
                else
                    dispatcherMessage.EndPointResponse = SetResponse(false, message.RsCode, response.Message);
                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

        }

        private string SetResponse(bool isSuccess, int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = isSuccess,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }

    }
}
