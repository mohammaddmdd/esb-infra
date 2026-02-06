using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Collections.Generic;
using Mediator.In.Cms.GetOrganizationBatchChargeDescriptions.Models;

namespace Mediator.In.Cms.GetOrganizationBatchChargeDescriptions
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                dispatcherMessage.EndPointModel.QueryStrings = GenerateQueryStringRequest(requestModel,dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var message = await requestManager.GetMessageWithCmsResponse(response.RsCode, response.InputData);

                var endpointResponse = message.RsCode == 1 ? ResultModel.Set(true, message.FaMessage, message.RsCode, response) : ResultModel.Set(false,!string.IsNullOrEmpty(response.Message)? response.Message: message.FaMessage, message.RsCode);

                dispatcherMessage.EndPointResponse = endpointResponse;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
        #region Private Metohds 
        private Dictionary<string, string> GenerateQueryStringRequest(RequestModel requestModel, DispatcherMessage dispatcherMessage)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            return new Dictionary<string, string>
             {
                   { "serviceName","getOrganizationBatchChargeDescriptions"},
                   { "userName", username},
                   { "password",password},
                   { "customerNumber", requestModel.CustomerNumber },
                   { "organizationId", requestModel.OrganizationId.ToString() },
                   { "batchId", requestModel.BatchId.ToString() },
                   { "firstResult", requestModel.FirstResult.ToString() },
                   { "maxResult", requestModel.MaxResult.ToString() }
             };
        }

        
        #endregion
    }
}
