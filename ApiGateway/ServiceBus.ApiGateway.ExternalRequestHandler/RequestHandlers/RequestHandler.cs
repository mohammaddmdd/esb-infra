using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.RequestHandlers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using ServiceBus.ApiGateway.ExternalRequestHandler.DB;
using ServiceBus.ApiGateway.ExternalRequestHandler.Ftp;
using ServiceBus.ApiGateway.ExternalRequestHandler.Http;
using ServiceBus.ApiGateway.ExternalRequestHandler.Kafka;
using ServiceBus.ApiGateway.ExternalRequestHandler.Mail;
using ServiceBus.ApiGateway.ExternalRequestHandler.Models;
using ServiceBus.ApiGateway.ExternalRequestHandler.Queue;
using ServiceBus.ApiGateway.ExternalRequestHandler.Sftp;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.RequestHandlers
{
	public class RequestHandler : IRequestHandler
	{
		private readonly ILogger<RequestHandler> _logger;
		private readonly IHttpRequestHandler _httpRequestHandler;
		private readonly IQueueRequestHandler _queueRequestHandler;
		private readonly IDbRequestHandler _dbRequestHandler;
		private readonly IFtpRequestHandler _ftpRequestHandler;
		private readonly IMailRequestHandler _mailRequestHandler;
		private readonly ISftpRequestHandler _sftpRequestHandler;
		private readonly IKafkaRequestHandler _kafkaRequestHandler;
		private readonly QueueConfiguration _queueOption;

		public RequestHandler(ILogger<RequestHandler> logger,
			IHttpRequestHandler httpRequestHandler,
			IQueueRequestHandler queueRequestHandler,
			IDbRequestHandler dbRequestHandler,
			IFtpRequestHandler ftpRequestHandler,
			IMailRequestHandler mailRequestHandler,
			ISftpRequestHandler sftpRequestHandler,
			IKafkaRequestHandler kafkaRequestHandler,
			QueueConfiguration queueOption
			)
		{
			_logger = logger;
			_httpRequestHandler = httpRequestHandler;
			_queueRequestHandler = queueRequestHandler;
			_dbRequestHandler = dbRequestHandler;
			_ftpRequestHandler = ftpRequestHandler;
			_mailRequestHandler = mailRequestHandler;
			_sftpRequestHandler = sftpRequestHandler;
			_kafkaRequestHandler = kafkaRequestHandler;
			_queueOption = queueOption;
		}

		public async Task<ResponseMessage> ProcessRequest(ExternalRequestModel model)
		{
			using var acticvity = ObservabilityHelper.AddToTrace($"ProcessRequest-{model.RequestKind}");

			string RId = "ReqId";
			ResponseMessage response = null;
			Stopwatch watcher = null;

			if (model.IsDirectCall)
			{
				watcher = new Stopwatch();
				watcher.Start();
			}
			else
			{
				if (model.NMSCorrelationID != null && ExtensionMethods.GetCorrelationIdFirsPart(_queueOption.EnableMultiWorkerProcess) != ExtensionMethods.GetQueueNameByRefNumber(model.NMSCorrelationID))
					RId = "JobId";
			}

			try
			{
				switch (model.RequestKind)
				{
					case ProxyReqKind.HttpRequest:
						{
							acticvity.SetActivityTag("HttpRequest_Method", model?.HttpRequest?.EndPointModel?.MethodName);
							acticvity.SetActivityTag("HttpRequest_Uri", model?.HttpRequest?.EndPointModel?.EndPointUri);

							using (LogContext.PushProperty(RId, $"{model.RequestId}_HttpReq"))
							{
								AddLoggerForProxy(model);
								response = await _httpRequestHandler.ProcessHttpRequest(model);
							}
							break;
						}
					case ProxyReqKind.QueueRequest:
						{
							acticvity.SetActivityTag("QueueRequest_ConnectionUri", model?.QueueRequest?.ConnectionUriString);
							acticvity.SetActivityTag("QueueRequest_WriteQueue", model?.QueueRequest?.WriteQueue);
							acticvity.SetActivityTag("QueueRequest_ReadQueue", model?.QueueRequest?.ReadQueue);

							using (LogContext.PushProperty(RId, $"{model.RequestId}_QReq"))
							{
								AddLoggerForProxy(model);
								response = await _queueRequestHandler.ProcessQueueRequest(model);
							}
							break;
						}
					case ProxyReqKind.DbRequest:
						{
							acticvity.SetActivityTag("DbRequest_ConnectionName", model?.DbRequest?.ConnectionName);

							using (LogContext.PushProperty(RId, $"{model.RequestId}_DbReq"))
							{
								AddLoggerForProxy(model);
								response = await _dbRequestHandler.ProcessDbRequest(model);
							}
							break;
						}
					case ProxyReqKind.FtpRequest:
						{
							acticvity.SetActivityTag("FtpRequest_ConnectionName", model?.FtpRequest?.ConnectionName);

							using (LogContext.PushProperty(RId, $"{model.RequestId}_FtpReq"))
							{
								AddLoggerForProxy(model);
								response = await _ftpRequestHandler.ProcessFtpRequest(model);
							}
							break;
						}
					case ProxyReqKind.MailRequest:
						{
							acticvity.SetActivityTag("MailRequest_ConnectionName", model?.MailRequest?.ConnectionName);
							acticvity.SetActivityTag("MailRequest_To", model?.MailRequest?.To);

							using (LogContext.PushProperty(RId, $"{model.RequestId}_MailReq"))
							{
								AddLoggerForProxy(model);
								response = await _mailRequestHandler.ProcessMailRequest(model);
							}
							break;
						}
					case ProxyReqKind.SftpRequest:
						{
							acticvity.SetActivityTag("SftpRequest_ConnectionName", model?.SftpRequest?.ConnectionName);

							using (LogContext.PushProperty(RId, $"{model.RequestId}_SftpReq"))
							{
								AddLoggerForProxy(model);
								response = await _sftpRequestHandler.ProcessSftpRequest(model);
							}
							break;
						}
					case ProxyReqKind.KafkaRequest:
						{
							acticvity.SetActivityTag("KafkaRequest_ServerAddress", model?.KafkaRequest?.ServerAddress);
							acticvity.SetActivityTag("KafkaRequest_TopicName", model?.KafkaRequest?.TopicName);

							using (LogContext.PushProperty(RId, $"{model.RequestId}_KafkaReq"))
							{
								AddLoggerForProxy(model);
								await _kafkaRequestHandler.ProcessKafkaRequest(model);
							}
							break;
						}
					default:
						{
							using (LogContext.PushProperty(RId, $"{model.RequestId}"))
							{
								_logger.LogInformation($@"RId: {model.RequestId} - OutOfRange {model.TextMessage.ToSafeJson()}");
							}
							break;
						}
				}

			}
			catch (Exception exception)
			{
				acticvity.AddActivityException(exception);
				watcher?.Stop();
				using (LogContext.PushProperty(RId, $"{model.RequestId}"))
				{
					_logger.LogError(exception, "exception In Process Request or Message");
					_logger.LogError(exception.InnerException, "Inner exception In Process Request or Message");
				}
			}
			finally
			{
				watcher?.Stop();
				if (model.IsDirectCall && response != null)
					response.EsbResponseTime = watcher.ElapsedMilliseconds;
			}

			return response;
		}

		private void AddLoggerForProxy(ExternalRequestModel model)
		{
			if (!model.IsDirectCall)
				_logger.LogInformation($@"IText WaitForRes: {model.WaitForResponse}.");
		}
	}
}
