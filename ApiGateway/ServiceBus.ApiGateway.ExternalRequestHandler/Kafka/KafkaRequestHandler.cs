using Apache.NMS;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.QueueProvider.Interfaces;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Kafka
{
    public class KafkaRequestHandler : IKafkaRequestHandler
    {
        private readonly ILogger<KafkaRequestHandler> _logger;
        private readonly IEventBusHandler<string> _kafkaHandler;
        private readonly IActiveMqHandler _activeMqHandler;


        public KafkaRequestHandler(ILogger<KafkaRequestHandler> logger, IEventBusHandler<string> kafkaHandler, IActiveMqHandler activeMqHandler)
        {
            _logger = logger;
            _kafkaHandler = kafkaHandler;
            _activeMqHandler = activeMqHandler;
        }

        public async Task<ResponseMessage> ProcessKafkaRequest(ExternalRequestModel model)
        {
            _logger.LogDebug($@"Start Proc KafkaReq.");
            var watcher = new Stopwatch();
            QueueResponseModel result;
            ResponseMessage responseMessage = null;
            try
            {
                _logger.LogDebug($"MessagIs: {model.KafkaRequest.ToJson()}");
                _kafkaHandler.PublishMessage(
                      null,
                      model.KafkaRequest.Body.ToSafeJson(),
                      model.KafkaRequest.TopicName,
                      model.KafkaRequest.ServerAddress,
                      model.KafkaRequest.Username,
                      model.KafkaRequest.Password, 
                      model.KafkaRequest.ClientId, 
                      model.KafkaRequest.UseSchemaRegistry);
                watcher.Stop();
                result = QueueResponseModel.CreateModel(true, QueueResponseState.Success, watcher.ElapsedMilliseconds, CurrentIp.Ip);

                responseMessage = new ResponseMessage
                {
                    IsSuccessStatusCode = true,
                    HttpStatusCode = (int)HttpStatusCode.OK,
                    RequestUrl = model.KafkaRequest.ServerAddress,
                    RequestId = model.RequestId,
                    ProxyResponseTime = watcher.ElapsedMilliseconds
                };

                if (model.KafkaRequest.ExtraInfo != null)
                    _logger.LogInformation($@"KafkaRequest IpAddress: {CurrentIp.Ip} , ProcessTime: {watcher.ElapsedMilliseconds}, MediatorName: {model?.KafkaRequest?.ExtraInfo?.MediatorName} , ModuleId : {model?.KafkaRequest?.ExtraInfo?.ModuleId}, ModuleName : {model?.KafkaRequest?.ExtraInfo?.ModuleName}, ModuleApiId : {model?.KafkaRequest?.ExtraInfo?.ModuleApiId}, ModuleApiName : {model?.KafkaRequest?.ExtraInfo?.ModuleApiName}, Zone : {model?.KafkaRequest?.ExtraInfo?.Zone}, RequestAddress : {model?.KafkaRequest?.ExtraInfo?.RequestAddress}, MediatorIndex : {model?.KafkaRequest?.ExtraInfo?.MediatorIndex}, EndPointAddress : {model?.KafkaRequest?.ExtraInfo?.EndPointUri}, State : {result.State}");

            }
            catch (Exception ex)
            {
                watcher.Stop();
                result = QueueResponseModel.CreateFailedModel(watcher.ElapsedMilliseconds, QueueResponseState.Failed, CurrentIp.Ip);
                responseMessage = new ResponseMessage
                {
                    IsSuccessStatusCode = false,
                    HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable,
                    RequestUrl = model.KafkaRequest.ServerAddress,
                    RequestId = model.RequestId,
                    ProxyResponseTime = watcher.ElapsedMilliseconds
                };

                _logger.LogError(ex, $@"SendKafkaRequest Exception: {ex.Message}");
            }
            finally
            {
                watcher.Stop();
            }

            _logger.LogDebug($@"SendKafkaRequest ResTime:{watcher.ElapsedMilliseconds} Res:{result.ToSafeJson()}");
            return responseMessage;
        }
    }
}
