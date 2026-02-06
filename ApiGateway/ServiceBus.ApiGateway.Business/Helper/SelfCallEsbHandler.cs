using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Polly;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Implementation;
using ServiceBus.ApiGateway.Core.Infra.TransactionStorageTemporary;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Helper
{
	public class SelfCallEsbHandler
	{
		private readonly ILogger<SelfCallEsbHandler> _logger;
		private readonly TransactionStorageTemporaryManager transactionStorageTemporaryManager;
		private EsbRequestDelegate requestDelegate;

		public SelfCallEsbHandler(
			ILogger<SelfCallEsbHandler> logger,
			SelfCallAppBuilder selfCallAppBuilder,
			TransactionStorageTemporaryManager transactionStorageTemporaryManager)
		{
			_logger = logger;
			this.transactionStorageTemporaryManager = transactionStorageTemporaryManager;
			requestDelegate = selfCallAppBuilder.RequestDelegate;
		}

		public async Task<ResponseMessage> Call(DispatcherMessage dispatcherMessage, ModuleApiStepModel currentStep)
		{
			(var provider, var scope, var requestResponse) = RequestResponseModel.Set(dispatcherMessage, HttpRequestCallType.SelfCall);

			if (currentStep.StepRunningKind == StepRunningKind.Sync)
				return await CallSync(requestResponse, currentStep, provider, scope, dispatcherMessage);

			return await CallAsync(requestResponse, currentStep, provider, scope, dispatcherMessage);
		}

		private Dictionary<string, string[]> GetResponseHeaders(RequestContext rc)
		{
			var result = new Dictionary<string, string[]>();
			try
			{
				return rc.Response.Headers.ToDictionary(x => x.Key, y => y.Value.ToArray());
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
			}
			return result;
		}

		private async Task<ResponseMessage> CallSync(RequestResponseModel providedRequestResponseModel, ModuleApiStepModel currentStep, object provider, object scope, DispatcherMessage dispatcherMessage)
		{
			_logger.LogInformation($"start selfcall esb {currentStep.StepRunningKind}");

			ResponseMessage responseMessage;
			Stopwatch stopwatch = Stopwatch.StartNew();
			stopwatch.Start();
			try
			{
				var context = CreateContextFromRequestResponse(providedRequestResponseModel, provider, scope);
				if (context.Request.Headers.Any(h => h.Key == "RequestGUID"))
					context.Request.Headers.Remove("RequestGUID");
				providedRequestResponseModel.RequestId = providedRequestResponseModel.RequestId + $"_{(currentStep.StepRunningKind == StepRunningKind.Async ? "Async_" : "Sync_")}{providedRequestResponseModel.HttpRequestCallType.ToString()}";
				context.Request.Headers.Add("RequestGUID", providedRequestResponseModel.RequestId);

				if (context.Request.Headers.Any(h => h.Key == "ApiKey"))
					context.Request.Headers.Remove("ApiKey");

				context.Request.Headers.Add("ApiKey", providedRequestResponseModel.Client.ApiKey);
				context.Request.Headers.Add("HttpRequestCallType", providedRequestResponseModel.HttpRequestCallType.ToString());

				if (currentStep.IsServiceLevelTransaction)
				{
					context.IsServiceLevelTransaction = currentStep.IsServiceLevelTransaction;
					context.ServiceLevelTransactions = new(dispatcherMessage.Transactions);
					_logger.LogDebug($"ServiceLevelTransaction current selfcall step active, current trx count: {dispatcherMessage.Transactions.Count}");
				}

				//using (LogContext.Push(new Core.Business.LogExtensions.InProcessRequestIdEnricher(context, currentStep.StepRunningKind == StepRunningKind.Async, HttpRequestCallType.SelfCall)))
				//using (LogContext.PushProperty(Core.Business.Constants.RequestId, providedRequestResponseModel.RequestId + $"_{(currentStep.StepRunningKind == StepRunningKind.Async ? "Async_" : "Sync_")}{providedRequestResponseModel.HttpRequestCallType.ToString()}"))
				using (LogContext.PushProperty("LoopIndex", ""))
				{
					_logger.LogInformation("selfcall esb invoking pipeline");
					await requestDelegate.Invoke(context);
					//var reshed = context.Response.Headers.ToList().ToDictionary();

					if (context.IsServiceLevelTransaction)
					{
						dispatcherMessage.Transactions = new(dispatcherMessage, transactionStorageTemporaryManager);
						dispatcherMessage.Transactions.AddRange(context.ServiceLevelTransactions.Select(m => (Transaction)m));
						dispatcherMessage.IsServiceLevelTransactionReverse = context.IsServiceLevelTransactionReverse;

						if (string.IsNullOrWhiteSpace(dispatcherMessage.TransactionId) && context.ServiceLevelTransactions.Count > 0)
						{
							var trx = (Transaction)context.ServiceLevelTransactions.FirstOrDefault();
							dispatcherMessage.TransactionId = trx.TransactionId;
						}
						_logger.LogDebug($"ServiceLevelTransaction executed selfcall, is reverse: {dispatcherMessage.IsServiceLevelTransactionReverse},  current trx count: {dispatcherMessage.Transactions.Count}");
					}

					responseMessage = new ResponseMessage
					{
						Content = Encoding.UTF8.GetString(context.Response.Body),
						ContentType = context.Response.ContentType,
						HttpStatusCode = context.Response.StatusCode,
						IsSuccessStatusCode = context.Response.StatusCode >= 200 && context.Response.StatusCode <= 299,
						Headers = GetResponseHeaders(context)
					};
					_logger.LogInformation($"selfcall esb invoked in {stopwatch.ElapsedMilliseconds} ms, and result is: {responseMessage.ToSafeJson()}");
				}

				stopwatch.Stop();
				responseMessage.EsbResponseTime = stopwatch.ElapsedMilliseconds;
			}
			catch (Exception ex)
			{
				_logger.LogError("selfcall esb has ERROR", ex);
				stopwatch.Stop();

				responseMessage = new ResponseMessage
				{
					IsSuccessStatusCode = false,
					HttpStatusCode = (int)HttpStatusCode.InternalServerError,
					EsbResponseTime = stopwatch.ElapsedMilliseconds
				};
			}
			_logger.LogInformation($"end selfcall esb {currentStep.StepRunningKind}");

			return responseMessage;
		}

		private Task<ResponseMessage> CallAsync(RequestResponseModel requestResponse, ModuleApiStepModel currentStep, object provider, object scope, DispatcherMessage dispatcherMessage)
		{

			ResponseMessage responseMessage;
			try
			{
				Task.Run(async () =>
				{
					using (var scope1 = ((IServiceProvider)provider).CreateScope())
					{
						await CallSync(requestResponse, currentStep, provider, scope1, dispatcherMessage);
					}
				});

				responseMessage = new ResponseMessage
				{
					IsSuccessStatusCode = true,
					HttpStatusCode = (int)HttpStatusCode.OK
				};

			}
			catch (Exception ex)
			{
				_logger.LogError("selfcall esb has ERROR", ex);
				responseMessage = new ResponseMessage
				{
					IsSuccessStatusCode = false,
					HttpStatusCode = (int)HttpStatusCode.InternalServerError
				};
			}

			_logger.LogInformation("end selfcall CallAsync");

			return Task.FromResult(responseMessage);
		}

		private RequestContext CreateContextFromRequestResponse(RequestResponseModel model, object provider, object scope)
		{
			var requestHeaders = new HeaderDictionary();
			var connectionInfo = new RequestConnectionInfo();
			foreach (var item in model.RequestHeaders)
				requestHeaders.Add(new KeyValuePair<string, StringValues>(item.Key, item.Value));
			if (model.RequestHeaders.Any(h => h.Key.ToLower() == "clientip"))
			{
				var ip = model.RequestHeaders.First(h => h.Key.ToLower() == "clientip").Value.FirstOrDefault();
				connectionInfo.Id = Guid.NewGuid().ToString("N").Substring(0, 7);
				connectionInfo.RemotePort = 1;
				connectionInfo.LocalIpAddress = IPAddress.Parse(ip);
				connectionInfo.RemoteIpAddress = IPAddress.Parse(ip);
			}
			else
			{
				connectionInfo.Id = Guid.NewGuid().ToString("N").Substring(0, 7);
				connectionInfo.RemotePort = 1;
				connectionInfo.LocalIpAddress = IPAddress.Parse("127.0.0.1");
				connectionInfo.RemoteIpAddress = IPAddress.Parse("127.0.0.1");
			}


			var context = new RequestContext(requestHeaders
			   , new HeaderDictionary(), connectionInfo, provider, scope)
			{
				Items = new Dictionary<object, object>()
			};

			context.Request.QueryString = new QueryString("");


			context.Request.Scheme = model.RequestUri.Scheme;
			context.Request.Host = new HostString(model.RequestUri.Host, model.RequestUri.Port);
			context.TraceIdentifier = Guid.NewGuid().ToString();
			context.Request.Path = PathString.FromUriComponent(model.RequestUri);
			context.Request.Method = model.HttpMethod.ToString();
			var body = model.RequestBodyBytes ?? Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(model.RequestBodyJson));

			context.Request.Body = body;
			context.RequestResponse = model;
			return context;
		}
	}
}