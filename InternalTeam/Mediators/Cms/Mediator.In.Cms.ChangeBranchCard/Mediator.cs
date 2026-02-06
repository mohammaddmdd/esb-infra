using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.In.Cms.ChangeBranchCard.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.In.Cms.ChangeBranchCard
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes
                .ConvertToString()
                .JsonDeserialize<RequestModel>();
                GenerateQueryStringRequest(dispatcherMessage, requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                if (message.RsCode != 1 && !string.IsNullOrEmpty(responseModel.Message))
                    message.FaMessage = responseModel.Message;
                dispatcherMessage.EndPointResponse = ResultModel.Set(message);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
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
                { "serviceName", "changeBranch" },
                { "userName", username },
                { "password", password },
                { "mainAccountNumber", requestModel.MainAccountNumber },
                { "oldBranchCode", requestModel.OldBranchCode },
                { "newBranchCode", requestModel.NewBranchCode }
             };
        }
        #endregion
    }
}
