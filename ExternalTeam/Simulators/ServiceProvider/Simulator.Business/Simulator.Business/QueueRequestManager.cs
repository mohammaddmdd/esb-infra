using Apache.NMS;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Serilog.Context;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.QueueProvider.Models;
using Simulator.Shared.Extensions;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models;
using Simulator.Shared.Models.ContextModels;
using Simulator.Shared.Models.QueueModels;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Business
{
    public class QueueRequestManager
    {
        //private readonly static ILoggerFactory _loggerFactory;
        //private readonly static ILogger<QueueRequestManager> _logger;
        private static IConfiguration _configuration;
        private static IActiveMqDynamicHandler _activeHandler;
        private static IAppBuilder _appBuilder;

        //static QueueRequestManager()
        //{
        //    _loggerFactory = new LoggerFactory();
        //    _logger = _loggerFactory.CreateLogger<QueueRequestManager>();
        //}

        public static void HandleQueueMessage(IConfiguration configuration, IActiveMqDynamicHandler activeHandler, IAppBuilder appBuilder)
        {
            try
            {
                _configuration = configuration;
                _appBuilder = appBuilder;
                _activeHandler = activeHandler;
                var connectionStrings = _configuration.GetSection("Queue").GetSection("Uri").Value;
                var username = _configuration.GetSection("Queue").GetSection("UserName").Value;
                var password = _configuration.GetSection("Queue").GetSection("Password").Value;
                var readQueueName = _configuration.GetSection("Queue").GetSection("ReadQueue").Value;


                activeHandler.CreateShareConnection(connectionStrings, username, password);
                var session = activeHandler.CreateSession(readQueueName, AcknowledgementMode.AutoAcknowledge);
                activeHandler.CreateConsumer(readQueueName, OnMessage);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error($"QueueRequestManager catch: {ex.Message}", ex);
                throw;
            }
        }

        #region PrivateMethods

        private static void OnMessage(IMessage message)
        {
            try
            {
                Task.Run(async () =>
                {
                    message.Acknowledge();
                    await ProccessMessage(message);
                }).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error($"QueueListenerException", ex);
            }
        }

        private static async Task ProccessMessage(IMessage message)
        {
            try
            {
                string corelation;
                if (!string.IsNullOrEmpty(message.NMSCorrelationID))
                    corelation = message.NMSCorrelationID;
                else
                    corelation = Guid.NewGuid().ToString("N");

                var textMessage = message as ITextMessage;
                var requestModel = JsonConvert.DeserializeObject<QueueRequestMessageModel>(textMessage.Text);
                //string inputOutputRelation = string.Empty;
                //if (!string.IsNullOrEmpty(CoRelationName) && message.Properties.Contains(CoRelationName))
                //    inputOutputRelation = message.Properties.GetString(CoRelationName);
                var writeQueueName = _configuration.GetSection("Queue").GetSection("WriteQueue").Value;
                await ProcessRequest(corelation, requestModel);

            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error("ProcessMessageExc", ex);
            }
        }

        private static async Task ProcessRequest(string coRelation, QueueRequestMessageModel requestModel)
        {
            try
            {
                var context = RequestContextFactory.CreateContextFromQueue(requestModel);
                var rid = context.Request.Headers["ESBRequestGUID"];
                using (LogContext.PushProperty("JobId", $"{rid}_QReq"))
                {
                    StaticLogger.Logger.Debug($"QueueRequestRecived: {rid}");
                    if (context.Request.Headers.Any(h => h.Key == "RequestGUID"))
                        context.Request.Headers.Remove("RequestGUID");

                    context.Request.Headers.Add("RequestGUID", coRelation);
                    CalculateRequestId(context);

                    await _appBuilder.RequestDelegate.Invoke(context);

                    await SendReply(Encoding.UTF8.GetString(context.Response.Body), coRelation);
                }
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error("ProcessRequestExc", ex);
            }
        }

        private static async Task SendReply(string responseMessage, string coRelationId)
        {
            try
            {
                var writeQueueName = _configuration.GetSection("Queue").GetSection("WriteQueue").Value;

                var replyModel = new QueueReplyMessage
                {
                    NMSCorrelationID = coRelationId,
                    RequestId = coRelationId,
                    ReplyMessage = responseMessage,
                    DeliveryMode = MsgDeliveryMode.Persistent,
                    NMSReplyTo = _activeHandler.GetDestination(writeQueueName)
                };
                //if (!string.IsNullOrEmpty(inputOutputRelation))
                //    replyModel.Properties = new List<ActiveMqProperty> { new ActiveMqProperty() { Name = CoRelationName, Type = ActiveMqPropertyType.String, Value = inputOutputRelation } };

                await _activeHandler.ReplyToQueue(replyModel);
            }
            catch (Exception ex)
            {
                StaticLogger.Logger.Error("SendReplyExc", ex);
            }
        }

        private static void CalculateRequestId(RequestContext context)
        {
            if (context.Request.Headers.All(e => e.Key != "ESBRequestGUID") && !IsGuid(context.Request.Headers["ESBRequestGUID"]))
                context.Request.Headers.Add(RequestIdentifier.HeaderKey, new[] { RequestIdentifier.GenerateID() });
            else if (context.Request.Headers["ESBRequestGUID"] == "" && !IsGuid(context.Request.Headers["ESBRequestGUID"]))
                context.Request.Headers[RequestIdentifier.HeaderKey] = RequestIdentifier.GetRequestId;
        }

        private static bool IsGuid(string value)
        {
            return Guid.TryParse(value, out _);
        }

        #endregion
    }
}