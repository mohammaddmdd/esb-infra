using Apache.NMS;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using SharedLibrary_Temp;
using System;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using OpenTelemetry.Context.Propagation;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.QueueProvider.Observability;

namespace ServiceBus.ApiGateway.BTS.ProcessByQueue
{
    public class BtsQueueRequestProcessor
    {
        #region poperties & constructors
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<BtsQueueRequestProcessor> _logger;
        private readonly IActiveMqDynamicHandler _activeMqDynamicHandler;

        public BtsQueueRequestProcessor(IServiceProvider serviceProvider, ILogger<BtsQueueRequestProcessor> logger,
            IActiveMqDynamicHandler activeMqDynamicHandler)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _activeMqDynamicHandler = activeMqDynamicHandler;
        }
        #endregion

        public async Task Process(IMessage message)
        {
            using var activity = message.AddConsumeMessageToTrace();

            var reqId = string.Empty;
            ITextMessage textMessage = null;
            IServiceScope scope = null;
            string response = "";
            try
            {
                reqId = message.Properties["RequestId"].ToString();
            }
            catch { }
            using (LogContext.PushProperty("ReqId", $"{reqId}"))
            {

                try
                {

                    textMessage = message as ITextMessage;


                    using (scope = _serviceProvider.CreateScope())
                    {
                        var messageToHandle = textMessage.Text.JsonDeserialize<DispatcherMessageHttpReq>();
                        using var _ = ObservabilityHelper.AddToTrace($"{messageToHandle?.HttpMethod} {messageToHandle?.EndPointModel?.EndPointUri}", ActivityKind.Internal, ActivityPriority.Medium);

                        var handler = scope.ServiceProvider.GetRequiredService<BtsMessageHandler>();
                        response = await handler.Handle(messageToHandle, scope);
                    }
                }
                catch (JsonSerializationException ex)
                {
                    activity.AddActivityException(ex);

                    List<string> errors = new List<string>();
                    if (ex.Data != null && ex.Data.Count != 0 && ex.Data.Contains("JsonSerializationRequiredError"))
                        errors.AddRange((List<string>)ex.Data["JsonSerializationRequiredError"]);

                    response = new ResponseMessage
                    {
                        HttpStatusCode = (int)HttpStatusCode.BadRequest,
                        IsSuccessStatusCode = false,
                        RequestId = reqId,
                        Content = new
                        {
                            RsCode = 1038,
                            Message = "داده ورودی نامعتبر",
                            IsSuccess = false,
                            ErrorList = errors
                        }.ToJson()
                    }.ToJson();
                }
                catch (Exception exception)
                {
                    activity.AddActivityException(exception);

                    scope?.Dispose();

                    _logger.LogError(exception, $@"Q:{message.NMSDestination.ToSafeString().Split('/').Last()} - Cid: {message.NMSCorrelationID} - ErrMsg: {textMessage} - {exception.Message}");
                    _logger.LogError(exception.InnerException, "Inner exception In Process Message");

                    response = new ResponseMessage
                    {
                        HttpStatusCode = (int)HttpStatusCode.InternalServerError,
                        IsSuccessStatusCode = false,
                        RequestId = reqId,
                        Content = new
                        {
                            RsCode = 0,
                            Message = "خطا در فراخوانی سرویس",
                            IsSuccess = false,
                        }.ToJson()
                    }.ToJson();
                }

                await ReplyResponseToQueue(new QueueReplyMessage()
                {
                    RequestId = reqId,
                    NMSCorrelationID = textMessage.NMSCorrelationID,
                    NMSReplyTo = GetDestinationReply(GetQueueNameByRefNumber(textMessage.NMSCorrelationID)),
                    ReplyMessage = response,
                });
            }
        }

        private IDestination GetDestinationReply(string queueName)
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

        private async Task ReplyResponseToQueue(QueueReplyMessage model)
        {
            _logger.LogDebug($@"Start Call Reply Res To Q");
            try
            {
                await _activeMqDynamicHandler.ReplyToQueue(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $@"ReplyResponseToQ");
            }
        }
    }
}
