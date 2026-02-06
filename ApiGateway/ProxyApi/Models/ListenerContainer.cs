//using Apache.NMS;
//using Microsoft.Extensions.Logging;
//using ProxyApi.Configs;
//using ProxyApi.Extensions;
//using ProxyApi.Interface;
//using Serilog.Context;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.QueueProvider.Interfaces;
//using Spring.Messaging.Nms.Core;
//using System;
//using System.Collections.Concurrent;
//using System.Diagnostics;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;

//namespace ProxyApi.Models
//{
//    public class ListenerContainer : IMessageListener
//    {
//        private readonly ILogger<ListenerContainer> _logger;
//        private readonly IHttpRequestHandler _httpRequestHandler;
//        private readonly IQueueRequestHandler _queueRequestHandler;
//        private readonly IDbRequestHandler _dbRequestHandler;
//        private readonly IFtpRequestHandler _ftpRequestHandler;
//        private readonly IMailRequestHandler _mailRequestHandler;
//        private readonly ISftpRequestHandler _sftpRequestHandler;
//        private readonly RRMConfiguration _configuration;
//        private readonly IKafkaRequestHandler _kafkaRequestHandler;


//        public ListenerContainer(
//            ILogger<ListenerContainer> logger,
//            IHttpRequestHandler httpRequestHandler,
//            IQueueRequestHandler queueRequestHandler,
//            IDbRequestHandler dbRequestHandler,
//            IFtpRequestHandler ftpRequestHandler,
//            IMailRequestHandler mailRequestHandler,
//            ISftpRequestHandler sftpRequestHandler,
//            RRMConfiguration configuration,
//            IKafkaRequestHandler kafkaRequestHandler
//        )
//        {
//            _logger = logger;
//            _httpRequestHandler = httpRequestHandler;
//            _queueRequestHandler = queueRequestHandler;
//            _dbRequestHandler = dbRequestHandler;
//            _ftpRequestHandler = ftpRequestHandler;
//            _mailRequestHandler = mailRequestHandler;
//            _sftpRequestHandler = sftpRequestHandler;
//            _kafkaRequestHandler = kafkaRequestHandler;
//            _configuration = configuration;
//        }


//        private ConcurrentDictionary<string, object> incomingRequests = new ConcurrentDictionary<string, object>();
//        public void OnMessage(IMessage message)
//        {
//            try
//            {
//                _logger.LogInformation($"Message Recived: {message.NMSCorrelationID}");

//                if (message.Properties.Contains("IsHealthCheck") && message.Properties.GetBool("IsHealthCheck"))
//                {
//                    _logger.LogDebug(@$"HealthCheck,WithDestination: {message.NMSDestination},CId:{message.NMSCorrelationID}");
//                    message.Acknowledge();
//                    return;
//                }
//                Stopwatch watcher = new Stopwatch();
//                watcher.Start();
//                while (incomingRequests.Count >= _configuration.MaxIncomingRequestCount)
//                {
//                    Thread.Sleep(_configuration.MaxIncomingRequestCheckingInterval);
//                    _logger.LogWarning($"QIncomeDelay: {message.NMSDestination.ToSafeString().Split('/').Last()}, {watcher.ElapsedMilliseconds}.");
//                }
//                _logger.LogInformation($"Message Recived. ActiveCount: {incomingRequests.Count}, Q: {message.NMSDestination.ToSafeString().Split('/').Last()}, Delay: {watcher.ElapsedMilliseconds}, MsgTStamp: {message.NMSTimestamp.ToSafeString()}. ");

//                watcher.Stop();
//                incomingRequests.TryAdd(message.NMSCorrelationID, null);
//                Task.Run(async () =>//todo
//                {
//                    message.Acknowledge();
//                    await RequestProcess(message);
//                    incomingRequests.TryRemove(message.NMSCorrelationID, out var _);
//                }).ConfigureAwait(false);

//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"ListenerContainer OnMessage Error- {ex.Message}");
//            }
//        }

//        private async Task RequestProcess(IMessage message)
//        {
//            var reqId = string.Empty;
//            ITextMessage textMessage = null;
//            try
//            {
//                reqId = message.Properties["RequestId"].ToString();

//                var waitForResponse = Convert.ToBoolean(message.Properties["WaitForResponse"].ToString());

//                textMessage = message as ITextMessage;
//                switch ((ProxyReqKind)message.NMSType.ToSafeInt())
//                {
//                    case ProxyReqKind.HttpRequest:
//                        {
//                            using (LogContext.PushProperty("JobId", $"{reqId}_HttpReq"))
//                            {
//                                _logger.LogInformation($@"IText WaitForRes: {waitForResponse}.");
//                                await _httpRequestHandler.ProcessHttpRequest(reqId, textMessage, waitForResponse);
//                            }
//                            break;
//                        }
//                    case ProxyReqKind.QueueRequest:
//                        {
//                            using (LogContext.PushProperty("JobId", $"{reqId}_QReq"))
//                            {
//                                _logger.LogInformation($@"IText WaitForRes: {waitForResponse}.");
//                                await _queueRequestHandler.ProcessQueueRequest(reqId, textMessage, waitForResponse);
//                            }
//                            break;
//                        }
//                    case ProxyReqKind.DbRequest:
//                        {
//                            using (LogContext.PushProperty("JobId", $"{reqId}_DbReq"))
//                            {
//                                _logger.LogInformation($@"IText WaitForRes: {waitForResponse}.");
//                                await _dbRequestHandler.ProcessDbRequest(reqId, textMessage, waitForResponse);
//                            }
//                            break;
//                        }
//                    case ProxyReqKind.FtpRequest:
//                        {
//                            using (LogContext.PushProperty("JobId", $"{reqId}_FtpReq"))
//                            {
//                                _logger.LogInformation($@"IText WaitForRes: {waitForResponse}.");
//                                await _ftpRequestHandler.ProcessFtpRequest(reqId, textMessage, waitForResponse);
//                            }
//                            break;
//                        }
//                    case ProxyReqKind.MailRequest:
//                        {
//                            using (LogContext.PushProperty("JobId", $"{reqId}_MailReq"))
//                            {
//                                _logger.LogInformation($@"IText WaitForRes:{waitForResponse}.");
//                                await _mailRequestHandler.ProcessMailRequest(reqId, textMessage, waitForResponse);
//                            }
//                            break;
//                        }
//                    case ProxyReqKind.SftpRequest:
//                        {
//                            using (LogContext.PushProperty("JobId", $"{reqId}_SftpReq"))
//                            {
//                                _logger.LogInformation($@"IText WaitForRes:{waitForResponse}.");
//                                await _sftpRequestHandler.ProcessSftpRequest(reqId, textMessage, waitForResponse);
//                            }
//                            break;
//                        }
//                    case ProxyReqKind.KafkaRequest:
//                        {
//                            using (LogContext.PushProperty("JobId", $"{reqId}_KafkaReq"))
//                            {
//                                _logger.LogInformation($@"IText WaitForRes: {waitForResponse}.");
//                                await _kafkaRequestHandler.ProcessKafkaRequest(reqId, textMessage, waitForResponse);
//                            }
//                            break;
//                        }
//                    default:
//                        {
//                            using (LogContext.PushProperty("JobId", $"{reqId}"))
//                            {
//                                _logger.LogInformation($@"RId: {reqId} - OutOfRange {textMessage.ToSafeJson()}");
//                            }
//                            break;
//                        }
//                }
//            }
//            catch (Exception exception)
//            {
//                using (LogContext.PushProperty("JobId", $"{reqId}"))
//                {
//                    _logger.LogError(exception, $@"Cid: {message.NMSCorrelationID} - ErrMsg: {textMessage} - {exception.Message} - Msg: {textMessage.ToSafeJson()}");
//                    _logger.LogError(exception, "exception In Process Message");
//                    _logger.LogError(exception.InnerException, "Inner exception In Process Message");
//                }
//            }
//        }
//    }
//}
