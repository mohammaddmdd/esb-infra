using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.SabtService.GetCompanyInfo.Models;

namespace Mediator.SabtService.GetCompanyInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(requestItem,
                    dispatcherMessage.ApiOptions["SabtUsername"],
                    dispatcherMessage.ApiOptions["SabtPassword"]
                ).ToJson().ConvertToBytes();

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException me)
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("SabtResponseIsNull", 0);

                var message = await requestManager.GetResultMessageByRsCode(response.CBIResponse?.RespCode == 0 ? 1 : 0);

                if (response.CBIResponse?.RespCode != 1 && !string.IsNullOrEmpty(response?.CBIResponse?.Error))
                    message.FaMessage = response.CBIResponse?.Error;
                else if (response.CBIResponse?.RespCode == 1)
                {
                    var customMessage = await requestManager.GetResultMessageByRsCode(800);
                    message.FaMessage = customMessage.FaMessage;
                }

                dispatcherMessage.EndPointResponse = Result.Set(message, message.RsCode == 1 ? response : null).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
