using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Helpers;
using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models;
using Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent
{
    /// <summary>
    /// ESBDGT-626
    /// دریافت پروفایل یک رویداد برای کسب‌وکار
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                        { ConstVariables.KeyNotinouToken, dispatcherMessage.ApiOptions[ConstVariables.ValueNotinouToken] }
                };

                HeadersHelper.AddHeaders(dispatcherMessage, header);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.EndPointModel.EndPointUri = string.Format(dispatcherMessage.GetEndPoint(), inputRequest.Id);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PodNotinouResponseIsNull", 0);

                var message = (!response.HasError.GetValueOrDefault(true)) ?
                    await requestManager.GetResultMessageByRsCode(1) :
                    await requestManager.GetThirdPartyResultMessages("PodNotinou", response.ErrorCode.ToSafeString());

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Create(message, message.RsCode == 1 ? response : null, logger).ToSafeJson();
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