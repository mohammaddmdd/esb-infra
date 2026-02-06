using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.ExternalRequestHandler.Configs;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Net;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.QueueProvider.Observability;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Models
{
    public class ActiveMqHandler : IActiveMqHandler
    {
        #region properties & constructors
        private readonly ILogger<ActiveMqHandler> _logger;
        private readonly IActiveMqDynamicHandler _dynamicHandler;
        private readonly IActiveMQExternalHandler _externalQueue;
        private readonly RRMConfiguration _rrmConfiguration;
        private readonly JsonConvertConfigs _jsonConvertConfigs;

        public ActiveMqHandler(
            ILogger<ActiveMqHandler> logger,
            IActiveMqDynamicHandler internalQueue,
            IActiveMQExternalHandler externalQueue,
            RRMConfiguration rrmConfiguration,
            JsonConvertConfigs jsonConvertConfigs)
        {
            _logger = logger;
            _dynamicHandler = internalQueue;
            _externalQueue = externalQueue;
            _rrmConfiguration = rrmConfiguration;
            _jsonConvertConfigs = jsonConvertConfigs;
        }
        #endregion

        public async Task<(bool, BatchTransaction)> AddTrxToQueue(DispatcherMessageHttpReq requestModel, string responseMessage)
        {
            _logger.LogDebug($@"Start Sending Trx Range To Q.");

            var dateTimeNow = DateTime.Now;
            var reqUrl = new Uri(requestModel.EndPointModel.EndPointUri).GetLeftPart(UriPartial.Authority);
            var transactions = new List<Transaction>()
            {
                new Transaction
                {
                    TransactionId = requestModel.TransactionId,
                    ClientId = requestModel.ClientId,
                    TransactionObject =new ProxyReverseTransaction
                    {
                        RequestBody = SmallDispatcherMessage.GetBase64(requestModel),
                        ResponseBody =!string.IsNullOrWhiteSpace(responseMessage)?Convert.ToBase64String(Encoding.UTF8.GetBytes(responseMessage)):"",
                        RequestUrl = reqUrl,
                        ProxyZone = "Proxy" + _rrmConfiguration.CurrentZone,
                    },
                    DataKind = (int)TransactionKind.ProxyReverse,
                    DataKindName = TransactionKind.ProxyReverse.ToString(),
                    CreateDateTime =dateTimeNow,
                    RequestId = requestModel.RequestId
                },
                new Transaction
                {
                    TransactionId = requestModel.TransactionId,
                    ClientId = requestModel.ClientId,
                    DataKind = (int)TransactionKind.Reverse,
                    DataKindName = TransactionKind.Reverse.ToString(),
                    CreateDateTime = dateTimeNow,
                    RequestId = requestModel.RequestId,
                    TransactionObject = new ReverseTransactionModel
                    {
                        RequestUrl = reqUrl,
                        EsbRequestZone = QueueExecutorZoneManager.Deserialize("Proxy" + _rrmConfiguration.CurrentZone)
                    }
                }
            };

            var model = ActiveMqSendTrxMessageRange.Create(ActiveMqTrxMessage.Set(transactions, _jsonConvertConfigs.DatetimeFormat), QueueExecutorZoneManager.Get(ActiveMqQueueName.Transactions));
            (var flagResult, var batchTransaction) = await SendingRangeTrxToQueue(model, requestModel.RequestId);
            _logger.LogDebug($@"End Sending Trx Range To Q Res:{flagResult}.");
            return (flagResult, batchTransaction);
        }

        public IDestination GetDestinationReply(string queueName)
        {
            //if (!_dynamicHandler.MessageDestinations.TryGetValue(queueName, out var destination))
            //    return _dynamicHandler.CreateDestination(queueName);
            return _dynamicHandler.GetDestination(queueName);
        }

        public async Task<bool> ReplyResponseToQueue(IActiveMqProcessMessage responseModel)
        {
            _logger.LogDebug($@"Start Call Reply Res To Q");
            bool responseObject;
            try
            {
                var model = new QueueReplyMessage()
                {
                    DeliveryMode = responseModel.DeliveryMode,
                    ReplyMessage = responseModel.Responsebody,
                    RequestId = responseModel.RequestId,
                    NMSCorrelationID = responseModel.NMSCorrelationID,
                    NMSReplyTo = responseModel.NMSReplyTo
                };

                var activity = ObservabilityHelper.GetCurrentActivity();
                activity?.WriteActivityTraceInfoOnQueueMessage(model);

				responseObject = await _dynamicHandler.ReplyToQueue(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $@"ReplyResponseToQueue -- {ex.Message}");
                throw;
            }
            return responseObject;
        }

        public Task<IQueueReplyMessage> ReplyResponseToQueue(IQueueReplyMessage queueReplyMessage)
        {
            throw new NotImplementedException();
        }

        public bool SendToExternalQueueAsync(IQueueSendExternalMessage model)
        {
            try
            {
                return _externalQueue.SendToQueueAsync(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return false;
            }
        }

        public async Task<bool> SendToExternalQueueSync(IQueueSendExternalMessage model, SmallExternalRequestModel smallModel = null)
        {
            try
            {
                if(_externalQueue.SendToQueueSync(model, smallModel: smallModel))
                    return true;

                await _externalQueue.SendFaileResponse(model, smallModel: smallModel);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return false;
            }
        }

        #region PrivateMethods

        private async Task<(bool, BatchTransaction)> SendingRangeTrxToQueue(IQueueSendRangeTrxMessage model, string requestId)
        {
            try
            {
                (var flagState, var batchTransaction) = await _dynamicHandler.SendRangeTrxToQueueAsync(model);
                _logger.LogDebug($@"End Call SendingToQueue.");
                return (flagState, batchTransaction);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return (false, null as BatchTransaction);
            }
        }


        #endregion

    }
}
