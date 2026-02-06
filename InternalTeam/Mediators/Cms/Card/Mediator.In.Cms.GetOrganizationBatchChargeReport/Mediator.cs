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
using Mediator.In.Cms.GetOrganizationBatchChargeReport.Models;

namespace Mediator.In.Cms.GetOrganizationBatchChargeReport
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                GenerateQueryStringRequest(dispatcherMessage, requestModel);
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
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>();
                var message = await requestManager.GetMessageWithCmsResponse(responseModel.RsCode, responseModel.InputData);
                if (message.RsCode == 1)
                    dispatcherMessage.EndPointResponse = EsbResultModel.Set(message, responseModel);
                else
                {
                    if (!string.IsNullOrEmpty(responseModel.Message))
                        message.FaMessage = responseModel.Message;
                    dispatcherMessage.EndPointResponse = EsbResultModel.Set(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        #region Private Methods 
        private void GenerateQueryStringRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["CMSHttpUsername"];
            var password = dispatcherMessage.ApiOptions["CMSHttpPassword"];
            dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
             {
                   { "serviceName", "getOrganizationBatchChargeReport" },
                   { "userName", username },
                   { "password", password },
                   { "customerNumber", requestModel.CustomerNumber },
                   { "organizationId", requestModel.OrganizationId.ToString() },
                   { "routingAccountId", requestModel.RoutingAccountId.ToString() },
                   { "chargeDateFrom", requestModel.ChargeDateFrom },
                   { "chargeDateTo", requestModel.ChargeDateTo },
                   { "firstResult", requestModel.FirstResult.ToString() },
                   { "maxResult", requestModel.MaxResult.ToString() }
             };
        }
        #endregion

    }
}
