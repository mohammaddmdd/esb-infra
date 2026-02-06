//using ProxyApi.Interface;
//using System;
//using System.Net;
//using Apache.NMS;
//using Microsoft.Extensions.Logging;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using ServiceBus.ApiGateway.Core.Business.Models;
//using System.Threading.Tasks;

//namespace ProxyApi.Models
//{
//    public class QueueRequestHandler : IQueueRequestHandler
//    {
//        private readonly ILogger<QueueRequestHandler> _logger;
//        private readonly IActiveMqHandler _activeMqHandler;

//        public QueueRequestHandler(ILogger<QueueRequestHandler> logger, IActiveMqHandler activeMqHandler)
//        {
//            _logger = logger;
//            _activeMqHandler = activeMqHandler;
//        }

//        public async Task ProcessQueueRequest(string reqId, ITextMessage message, bool waitForResponse)
//        {
//            _logger.LogInformation($@"Start Proc QReq.");
//            try
//            {
//                var requestModel = message.Text.JsonDeserialize<ExternalQueueRequestModel>();
//                _logger.LogDebug($"MessagIs: {requestModel.ToJson()}");

//                requestModel.CorrelationId = message.NMSCorrelationID;

//                string responseBody;
//                if (requestModel.IsAsync)
//                {
//                    if (_activeMqHandler.SendToExternalQueueAsync(requestModel))
//                    {
//                        responseBody = new ResponseMessage
//                        {
//                            IsSuccessStatusCode = true,
//                            HttpStatusCode = (int)HttpStatusCode.OK,
//                            RequestUrl = requestModel.ConnectionUriString,
//                            RequestId = requestModel.RequestId
//                        }.ToSafeJson();
//                    }
//                    else
//                    {
//                        responseBody = new ResponseMessage
//                        {
//                            IsSuccessStatusCode = false,
//                            HttpStatusCode = (int)HttpStatusCode.ServiceUnavailable,
//                            RequestUrl = requestModel.ConnectionUriString,
//                            RequestId = requestModel.RequestId
//                        }.ToSafeJson();
//                    }

//                    _logger.LogInformation($@"Sender Set Config NoReply Res {responseBody}.");
//                }
//                else
//                {
//                     var result = await _activeMqHandler.SendToExternalQueueSync(requestModel);

//                    _logger.LogInformation($@"Sender Set Config Reply Res :{result}.");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, ex.Message);
//            }
//        }
       
//    }
//}
