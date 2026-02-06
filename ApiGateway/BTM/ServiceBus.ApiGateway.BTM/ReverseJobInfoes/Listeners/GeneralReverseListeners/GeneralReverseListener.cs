using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Apache.NMS;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.QueueProvider.Interfaces;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners
{
    public class GeneralReverseListener : IMessageListener<GeneralReverseListener>
    {
        private readonly ILogger<GeneralReverseListener> _logger;
        private readonly IActiveMqHandler _activeMqHandler;
        private readonly NodeControlManager nodeControlManager;
        private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;

        public IServiceProvider Services { get; }

        public GeneralReverseListener(ILogger<GeneralReverseListener> logger, IActiveMqHandler activeMqHandler,
            IServiceProvider services, NodeControlManager nodeControlManager, IActiveMqDynamicHandler activeMqDynamicHandler)
        {
            _logger = logger;
            _activeMqHandler = activeMqHandler;
            Services = services;
            this.nodeControlManager = nodeControlManager;
            _activeMqDynamicHandler = activeMqDynamicHandler;
        }

        public void OnMessage(IMessage message)
        {
            try
            {
                message.Acknowledge();

                if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
                {
                    _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
                    nodeControlManager.DecreaseRequestCount(message.NMSDestination.ToString());
                    return;
                }

                Task.Run(async () => await RequestProcess(message)).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ListenerContainer OnMessage Err");
            }

        }

        private async Task RequestProcess(IMessage message)
        {
            var reqId = message.Properties["RequestId"].ToString();
            using (LogContext.PushProperty("JobId", $"{reqId}_RevListener"))
            {
                try
                {
                    var textMessage = message as ITextMessage;
                    string qName = textMessage.NMSDestination.ToString();

                    var btsCall = false;
                    if (message.Properties.Contains("BtsCall"))
                        btsCall = (bool)message.Properties["BtsCall"];

                    BtmGeneralReverseRequest messageBody;
                    if (btsCall)
                        messageBody = textMessage.Text.JsonDeserialize<BtmGeneralReverseRequest>();
                    else
                    {
                        var dispatcherMessageModel = textMessage.Text.JsonDeserialize<DispatcherMessageHttpReq>();
                        messageBody = dispatcherMessageModel.BodyBytes.ConvertToString().JsonDeserialize<BtmGeneralReverseRequest>();
                    }

                    _logger.LogInformation($"RevListener Recived Msg. ReqID: {reqId}, transactionId: {messageBody.TransactionId}");

                    if (string.IsNullOrWhiteSpace(messageBody.TransactionId))
                    {
                        nodeControlManager.DecreaseRequestCount(qName);
                        _logger.LogError($"RevListener Recived Msg. ReqID: {reqId} transactionId is null");
                        return;
                    }

                    messageBody.RequestId = reqId;
                    if (message.Properties.Contains("ExtraData"))
                        messageBody.Token = message.Properties.GetString("ExtraData");

                    string responseBody;
                    using (var scope = Services.CreateScope())
                    {
                        var reverseService = scope.ServiceProvider.GetRequiredService<IBtmGeneralReverseHandler>();
                        var result = await reverseService.Reverse(messageBody);
                        var transformedResult = await Transform(btsCall, result);
                        responseBody =  new ResponseMessage
                        {
                            IsSuccessStatusCode = result.IsSuccess,
                            Content = transformedResult,
                            RequestId = messageBody.RequestId,
                        }.ToSafeJson(); ;
                    }

                    QueueResponse model = BuildQueueResponse(messageBody, responseBody, message.NMSCorrelationID);

                    nodeControlManager.DecreaseRequestCount(qName);

                    await _activeMqHandler.ReplyResponseToQueue(model);

                    _logger.LogInformation($"RevListener finished. ReqID : {reqId}");

                }
                catch (Exception exception)
                {
                    _logger.LogError(exception, $"Cid: {message.NMSCorrelationID}, ReqId: {reqId}");
                }
            }
        }

        private async Task<string> Transform(bool btsCall, BtmGeneralReverseResponse result)
        {
            if (btsCall)
                return result.ToSafeJson();


            if (result.IsSuccess)
                return (await ApiResultSuccess<IEnumerable<object>>.Create(result.Data)).ToSafeJson();

            if (string.IsNullOrWhiteSpace(result.Message) && result.RsCode == 0)
                return (await ApiResultFailed<IEnumerable<object>>.Create()).ToSafeJson();

            return (await ApiResultFailed<IEnumerable<object>>.Create(result.Message, result.RsCode)).ToSafeJson();
        }


        private QueueResponse BuildQueueResponse(BtmGeneralReverseRequest request, string responseBody, string NMSCorrelationID)
        {
            var response = new QueueResponse
            {
                RequestId = request.RequestId,
                Responsebody = responseBody,
                NMSCorrelationID = NMSCorrelationID
            };

            if (request.BtsCall)
                response.ReplyToName = QueueExecutorZoneManager.Get(ActiveMqQueueName.ReverseTransactionResponses).QueueName;
            else
                response.NMSReplyTo = GetDestinationReply(GetQueueNameByRefNumber(NMSCorrelationID));


            return response;
        }

        public IDestination GetDestinationReply(string queueName)
        {
            if (!_activeMqDynamicHandler.MessageDestinations.TryGetValue(queueName, out var destination))
            {
                return _activeMqDynamicHandler.CreateDestination(queueName);
            }

            return destination;
        }

        private string GetQueueNameByRefNumber(string coRelationId)
        {
            return coRelationId.SplitString(":").FirstOrDefault();

        }
    }
}
