using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Cms.ChangeCardMainAccountNumber
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                var mediatorOptions = dispatcherMessage.ApiOptions;
                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"serviceName", "changeCardMainAccountNumber"},
                    {"userName", mediatorOptions["CMSHttpUsername"]},
                    {"password", mediatorOptions["CMSHttpPassword"]},
                    {"cardPAN", request.CardNumber},
                    {"mainAccountNumber", request.MainAccountNumber},
                    {"customerNo", request.CustomerNo},
                    { "deviceIP", request.DeviceIP },
                    { "terminalId", request.TerminalId },
                    { "terminalTypeCode", request.TerminalTypeCode }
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
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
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
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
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
