using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.ReverseSterategies;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using System.Text;
using System.Net;
using Serilog.Context;
using ServiceBus.ApiGateway.Business.Requesthandler.BatchTransactions.RunningStrategies;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.Business.RequestHandler.BatchTransactions.RunningStrategies.Sterategies
{
	public abstract class BatchRunningSterategy : IRunningStrategy
	{

		public List<RequestContext> Responses { get; set; }
		public List<string> TransactionIds { get; set; }
		public FailedBatchResponse FailedResponse { get; set; }
		public Dictionary<int, FailedBatchResponse> FailedResponses { get; set; }
		public object[] ToProcessItems { get; set; }
		public bool IsReversed { get; set; }

		protected BatchRunningSterategy()
		{
			Responses = new List<RequestContext>();
			TransactionIds = new List<string>();
			FailedResponse = new FailedBatchResponse();
			IsReversed = false;
		}

		public async Task RunAsync(ToProcess toProcess)
		{
			await SendRequestAndCollectResponses(toProcess);
			await PrepareResponse(toProcess);
		}

		public abstract Task SendRequestAndCollectResponses(ToProcess toProcess);

		protected async Task PrepareResponse(ToProcess toProcess)
		{
			var mainRequestResponse = (RequestResponseModel)toProcess.MainRequestContext.RequestResponse;
			(string EsbResponseTimes, string ProxyResponseTimes) reqLog = (string.Empty, string.Empty);

			for (var i = 0; i < Responses.Where(a => a != null).Count(); i++)
				RequestLogLoopProc((RequestResponseModel)Responses[i].RequestResponse, i.ToString(), ref reqLog);

			//call out of loop steps
			if (mainRequestResponse.Module.RequestModuleApi.LastIterationMediatorIndex < mainRequestResponse.Module.RequestModuleApi.ModuleApiSteps.Count(m => m.IsActive) - 1)
			{
				toProcess.Logger.LogWithState("Calc Parallel ResMessage byMediator" , mainRequestResponse?.Module?.RequestModuleApi?.LogState);


				toProcess.MainRequestContext.BatchRequestModel.FirstMediatorIndex = mainRequestResponse.Module.RequestModuleApi.LastIterationMediatorIndex + 1;
				toProcess.MainRequestContext.BatchRequestModel.StepCount = mainRequestResponse.Module.RequestModuleApi.ModuleApiSteps.Count(m => m.IsActive) - mainRequestResponse.Module.RequestModuleApi.LastIterationMediatorIndex - 1;


				using (LogContext.PushProperty("LoopIndex", $"_FinalizeBatch"))
					await toProcess.GroupPipelineHandler.CallSync(toProcess.MainRequestContext , mainRequestResponse?.Module?.RequestModuleApi?.LogState);

				//toProcess.ResponseMessage = await toProcess.Dispatcher.SendRequestToEndpointAsync(
				//    new DispatcherMessage(toProcess.RedirectContext, toProcess.RequestManager, null,
				//        toProcess.ModuleApi.LastIterationMediatorIndex + 1,
				//        toProcess.ModuleApi.ModuleApiSteps.Count - toProcess.ModuleApi.LastIterationMediatorIndex - 1)
				//    {
				//        GlobalExtra = toProcess.GlobalExtra,
				//        GlobalResponses = Responses,
				//        FirstStepIndex = toProcess.ModuleApi.LastIterationMediatorIndex + 1,
				//        GlobalInputBody = toProcess.RequestBody,
				//        GlobalLoopIndex = -1, //handel no repeat IncomingHttpRequest Log
				//        SmallReqResModel = new SmallRequestResponseModel() { EsbCacheItemModel = Responses.SelectMany(a => a.SmallReqResModel.EsbCacheItemModel).ToList() }
				//    });
			}
			else
			{
				toProcess.Logger.LogWithState("Calc Parallel ResMessage byDefault", mainRequestResponse?.Module?.RequestModuleApi?.LogState);
				mainRequestResponse.EsbResponseMessage = await CalculateParallelResponseMessage(Responses, toProcess);
			}

			RequestLogLoopProc(mainRequestResponse, "outLoop", ref reqLog);

			mainRequestResponse.EsbResponseTimes = !string.IsNullOrEmpty(reqLog.EsbResponseTimes) ? reqLog.EsbResponseTimes : null;
			mainRequestResponse.ProxyResponseTimes = !string.IsNullOrEmpty(reqLog.ProxyResponseTimes) ? reqLog.ProxyResponseTimes : null;
		}

		protected async Task SendRequest(RequestContext requestContext, ToProcess toProcess)
		{
			var requestResponse = (RequestResponseModel)requestContext.RequestResponse;

			try
			{
				await toProcess.GroupPipelineHandler.CallSync(requestContext , requestResponse?.Module?.RequestModuleApi?.LogState);
			}
			catch (Exception ex)
			{
				var filledResponse = new ExceptionHandlerResponse
				{
					HttpStatusCode = (HttpStatusCode)requestContext.Response.StatusCode,
					ContentType = requestResponse.ContentType
				};

				await toProcess.ExceptionServiceHandlers.HandleAndGetResponse(requestResponse, ex, filledResponse, GetServiceBusVersion(requestResponse.RequestHeaders));

				requestResponse.ResponseBody = filledResponse.Body;
				requestContext.Response.StatusCode = (int)filledResponse.HttpStatusCode;
				requestResponse.ContentType = filledResponse.ContentType;
			}

		}


		protected async Task SendParallelRequest(RequestContext requestContext, ToProcess toProcess)
		{
			using (var scope = requestContext.RequestServices.CreateScope())
			{
				await SendRequest(requestContext, toProcess);
			}
		}

		protected RequestContext CreateRequestContext(RequestContext mainRequestContext, object input, int index)
		{
			var mainReqRes = (RequestResponseModel)mainRequestContext.RequestResponse;

			var requestResponse = mainReqRes.DeepCopy();
			//var requestContext = mainRequestContext.DeepCopy(requestResponse);
			var requestContext = mainRequestContext.DeepCopy(requestResponse, mainRequestContext.Scope, index);
			requestResponse.RequestId = requestResponse.RequestId + "_" + index;
			requestContext.BatchRequestModel = new BatchRequestModel
			{
				FirstMediatorIndex = 0,
				StepCount = requestResponse.Module.RequestModuleApi.LastIterationMediatorIndex + 1,
				BatchIndex = index,
				MainRequestBody = mainRequestContext.Request.BodyContent,
				ExtraValues = mainRequestContext.BatchRequestModel.GlobalExtraValues[index],
				GlobalExtraValues = mainRequestContext.BatchRequestModel.GlobalExtraValues
			};

			requestResponse.IncomingHttpRequestBody = input.ToJson();

			requestResponse.RequestBodyBytes =
				requestContext.Request.Body =
				Encoding.UTF8.GetBytes(requestResponse.IncomingHttpRequestBody);

			//requestResponse.Module.RequestModuleApi.RunningStrategy = 0;
			//requestContext.RequestResponse = requestResponse; //Todo Check is Need

			return requestContext;
		}

		protected abstract Task SetResponsesAsFailed(ToProcess toProcess);
		protected void CollectTids(RequestContext requestContext)
		{
			if (!string.IsNullOrWhiteSpace(requestContext.BatchRequestModel.TransactionId))
				TransactionIds.Add(requestContext.BatchRequestModel.TransactionId);

			//toProcess.MainRequestContext.BatchRequestModel.GlobalExtraValues.TryAdd(requestContext.BatchRequestModel.BatchIndex, requestContext.BatchRequestModel.ExtraValues);//todo: add or new?
		}

		private void RequestLogLoopProc(RequestResponseModel model, string text, ref (string EsbResponseTimes, string ProxyResponseTimes) reqLog)
		{
			if (!string.IsNullOrEmpty(model.EsbResponseTimes))
			{
				reqLog.EsbResponseTimes += !string.IsNullOrEmpty(reqLog.EsbResponseTimes) ? ";" : "";
				reqLog.EsbResponseTimes += $"{text}:" + model.EsbResponseTimes.TrimEnd(',');
			}

			if (!string.IsNullOrEmpty(model.ProxyResponseTimes))
			{
				reqLog.ProxyResponseTimes += !string.IsNullOrEmpty(reqLog.ProxyResponseTimes) ? ";" : "";
				reqLog.ProxyResponseTimes += $"{text}:" + model.ProxyResponseTimes.TrimEnd(',');
			}
		}

		private async Task<ResponseMessage> CalculateParallelResponseMessage(List<RequestContext> responses, ToProcess toProcess)
		{
			if (responses == null || !responses.Any())
				throw new Exception("No response found");

			var reqRes = (RequestResponseModel)toProcess.MainRequestContext.RequestResponse;

			ResponseMessage response;
			if (!reqRes.RequestBodyBytes.ConvertToString().Trim().StartsWith('[') && !reqRes.RequestHeaders.ContainsKey("BatchInputField"))
			{
				reqRes.IncomingHttpRequestBody = ((RequestResponseModel)responses.First().RequestResponse).IncomingHttpRequestBody;

				if (!string.IsNullOrWhiteSpace(toProcess.MainRequestContext.UserClaim))
					toProcess.MainRequestContext.UserClaim = responses.First().UserClaim;

				response = new ResponseMessage()
				{
					Content = ((RequestResponseModel)responses.First().RequestResponse).ResponseBody,
					ContentType = "application/json",
					HttpStatusCode = 200,
					IsSuccessStatusCode = true,
					RequestId = reqRes.RequestId,
				};
				return response;
			}

			if (!string.IsNullOrWhiteSpace(toProcess.MainRequestContext.UserClaim))
				toProcess.MainRequestContext.UserClaim = responses.Select(a => string.IsNullOrWhiteSpace(a.UserClaim) ? null : a.UserClaim.JsonDeserialize<object>()).ToJson();

			reqRes.IncomingHttpRequestBody = "[" + responses.Select(a => ((RequestResponseModel)a.RequestResponse).IncomingHttpRequestBody)
				.Aggregate((a, b) => a + "," + b) + "]";

			var unsuccessResult = SetUnsuccessfulResult(await toProcess.RequestManager.GetResultMessageByRsCode(3055))
				.JsonDeserialize<object>();

			var responseList = responses
				.Select(a => a != null ? ((RequestResponseModel)a.RequestResponse).ResponseBody.JsonDeserialize<object>() : unsuccessResult
				).ToList();
			response = new ResponseMessage();
			if (FailedResponse.ShouldReverseBatch)
				response = ResponseMessage.Create(new Message() { RsCode = FailedResponse.FailedRsCode, FaMessage = FailedResponse.FailedMessage }, responseList, "application/json");
			else
				response = ResponseMessage.Create(await toProcess.RequestManager.GetResultMessageByRsCode(1), responseList, "application/json");

			return response;
		}

		private int GetServiceBusVersion(Dictionary<string, string[]> headers)
		{
			try
			{
				var acceptVersionHeader = headers["Accept-Version"].FirstOrDefault();
				return acceptVersionHeader.ToSafeInt(2);
			}
			catch (Exception)
			{
				return 2;
			}
		}

		protected string SetUnsuccessfulResult(Message message, List<ErrorItems> errorItems = null)
		{
			string result;
			if (errorItems != null)
				result = new
				{
					IsSuccess = false,
					message.RsCode,
					Message = message.FaMessage,
					ErrorList = errorItems
				}.ToJson();
			else
				result = new
				{
					IsSuccess = false,
					message.RsCode,
					Message = message.FaMessage
				}.ToJson();

			return result;
		}

		private ResponseMessage _reversingResponse = null;
		public async Task<ResponseMessage> GetReversingResponse(ToProcess toProcess)
		{
			if (_reversingResponse == null)
				_reversingResponse = new ResponseMessage
				{
					Content = SetUnsuccessfulResult(await toProcess.RequestManager.GetResultMessageByRsCode(1976)),//TransactionInReversing
					ContentType = "application/json",
					IsSuccessStatusCode = false,
				};

			return _reversingResponse;
		}

		private ResponseMessage _failedResponse = null;
		public async Task<ResponseMessage> GetFailedResponse(ToProcess toProcess)
		{
			if (_failedResponse == null)
				_failedResponse = new ResponseMessage
				{
					Content = SetUnsuccessfulResult(await toProcess.RequestManager.GetResultMessageByRsCode(3055)),//FailedTransaction
					ContentType = "application/json",
					IsSuccessStatusCode = false,
				};

			return _failedResponse;
		}
	}
}
