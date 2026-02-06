using Mediator.In.SUPPS.Wrapper.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.SUPPS.Wrapper
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var suppsToken = dispatcherMessage.GetExtraValue<string>("SuppsToken");
                if (string.IsNullOrEmpty(suppsToken))
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    SetResult(dispatcherMessage, message);
                    dispatcherMessage.IsSuccessStatusCode = false;
                    return;
                }

                AddTokenToHeader(dispatcherMessage, suppsToken);

                dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    SetResult(dispatcherMessage, message);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    SetResult(dispatcherMessage, message);
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private void SetResult(DispatcherMessage dispatcherMessage, Message message)
        {
            var result = JObject.Parse(dispatcherMessage.EndPointResponse);

            var response = new ResponseModel<JObject>
            {
                IsSuccess = message.RsCode == 1,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                ErrorList = null,
                ResultData = result
            };

            dispatcherMessage.EndPointResponse = response.ToJson();
        }

        private void AddTokenToHeader(IDispatcherMessage dispatcherMessage, string token)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { token });
            else
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { token };
        }

    }
}
