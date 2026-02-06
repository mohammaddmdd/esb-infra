using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Collections.Generic;

namespace Mediator.Cms.CancelPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = Encoding.UTF8.GetString(dispatcherMessage.BodyBytes).JsonDeserialize<RequestModel>();
                var mediatorOptions = dispatcherMessage.ApiOptions;
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"serviceName","cancelPayment"},
                    {"userName",  mediatorOptions["CMSHttpUsername"]},
                    {"password",mediatorOptions["CMSHttpPassword"]},
                    {"cardPAN", request.CardPAN},
                    {"paymentRefNumber", request.PaymentRefNumber},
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
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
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
