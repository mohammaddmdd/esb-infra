using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.Threading.Tasks;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.IPG.DbLayer.Models;
using Mediator.IPG.Shareds;

namespace Mediator.IPG.DbLayer
{
    public class DbManagement
    {
        private readonly ILogger logger;
        private readonly DispatcherMessage dispatcherMessage;
        private readonly IRequestManager requestManager;
        private readonly IBackendCacheService cacheService;

        public DbManagement(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService)
        {
            logger = _logger;
            dispatcherMessage = _dispatcherMessage;
            requestManager = _requestManager;
            cacheService = _cacheService;
        }

        public static DbManagement Create(DispatcherMessage _dispatcherMessage, ILogger _logger, IRequestManager _requestManager, IBackendCacheService _cacheService)
        {
            return new DbManagement(_dispatcherMessage,_logger,_requestManager,_cacheService);
        }

        public async Task<string> Get(DataBaseRequest dataBaseRequest)
        {
            var dbRequest = DbRequestModel.Create(
                 requestId: dispatcherMessage.RequestId,
                 connectionName: dispatcherMessage.ApiOptions[SettingConst.DbConnectionName],
                 timeOut: dispatcherMessage.ApiOptions[SettingConst.DbTimeOutCommand].ToSafeInt(),
                 maxRetryCount: dispatcherMessage.ApiOptions[SettingConst.DbMaxRetryCountExecute].ToSafeInt(),
                 commandText: dataBaseRequest.Command,
                 parameters: dataBaseRequest.Parameters,
                 dbKind: (DbKind)Enum.Parse(typeof(DbKind), dispatcherMessage.ApiOptions[SettingConst.DbKind]),
                 commandOperator: dataBaseRequest.CommandOperator,
                 useSingletonConnection: dispatcherMessage.ApiOptions[SettingConst.DbConnectionIsSingleton].ToSafeBool());

            var response = await CallDataBase(dbRequest);

            return response.Body;
        }

        private async Task<IQueueResponseModel> CallDataBase(DbRequestModel dbRequest)
        {
            var response = await requestManager.DirectDbCall(dbRequest, dispatcherMessage.ClientId, dispatcherMessage.RequestId, dispatcherMessage.ApiOptions[SettingConst.DbRequestQueueName]);

            if (response != null)
            {
                if (response.IsSuccess)
                {
                    logger.LogInformation($@"Res State: {response.State} -- ResTime: {response.ProxyResponseTime}");
                    return response;
                }
                else
                    logger.LogWarning($@"Res State: {response.State} -- ResTime: {response.ProxyResponseTime}");
            }
            else
                logger.LogWarning("responseMessage null");

            if (response?.State == QueueResponseState.TimeOut)
                throw new MediatorException("ReqTimeout", 804);
            else
                throw new MediatorException("ReqFailed", 804);
        }
    }
}
