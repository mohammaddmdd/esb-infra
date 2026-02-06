using Mediator.Cms.GetCardAccountDetailInfoV2.Models;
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

namespace Mediator.Cms.GetCardAccountDetailInfoV2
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
                    {"serviceName", "getCardAccountDetailInfoV2"},
                    {"userName", mediatorOptions["CMSHttpUsername"]},
                    {"password", mediatorOptions["CMSHttpPassword"]},
                    {"viewDetailType", request.ViewDetailType.ToSafeString()},
                };
                if (!string.IsNullOrEmpty(request.CardNumber))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("cardPAN", request.CardNumber);
                if (!string.IsNullOrEmpty(request.FileNumber))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("fileNumber", request.FileNumber);
                if (!string.IsNullOrEmpty(request.NationalId))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("nationalId", request.NationalId);
                if (!string.IsNullOrEmpty(request.ClientType))
                    dispatcherMessage.EndPointModel.QueryStrings.Add("clientType", request.ClientType);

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
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<CardAccountDetailInfoResponseVo>();
                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);
                dispatcherMessage.EndPointResponse = message.RsCode == 1
                    ? ResultModel.Set(true, message.FaMessage, message.RsCode, response)
                    : ResultModel.Set(false, string.IsNullOrEmpty(response.Message)? message.FaMessage : response.Message, message.RsCode);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
