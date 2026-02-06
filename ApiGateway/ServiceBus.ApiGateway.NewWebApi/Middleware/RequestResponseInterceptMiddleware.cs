using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Apache.NMS;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using ServiceBus.QueueProvider.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using OpenTelemetry;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Infra.Observability;


namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    public class RequestResponseInterceptMiddleware
    {
        private readonly EsbRequestDelegate _next;
        private readonly ILogger _logger;

        public RequestResponseInterceptMiddleware(EsbRequestDelegate next,
            ILogger<RequestResponseInterceptMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(RequestContext context, IIncrementThrottleHandler incrementThrottleHandler,
            IRequestResponseSettingHandler requestResponseSettingHandler, IRequestManager requestManager)
        {
            using var activity = ObservabilityHelper.AddToTrace("RequestResponseInterceptMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Low);

            var originalBodyStream = context.Response.Body;

            //byte[] responseBodyStream; 
            //context.Response.Body = responseBodyStream;

            await _next.Invoke(context);
            var requestResponse = context.GetRequestResponse();

            string responseBody;
            if (requestResponse.EsbResponseMessage != null)
            {
                if (SystemSettings.RequestManagerOptions.CheckThrottleLimitations &&
                    requestResponse.EsbResponseMessage.IsSuccessStatusCode &&
                    requestResponse.HttpRequestCallType == HttpRequestCallType.OriginalCall)
                    _ = incrementThrottleHandler.HandleAsync(requestResponse);

                if (requestResponse.SubscriptionApi != null)
                {
                    if (requestResponse.SubscriptionApi.IsResponseEncryptionMandatory)
                        await requestResponseSettingHandler.Encrypt(requestResponse.EsbResponseMessage, requestResponse.Client);

                    if (requestResponse.SubscriptionApi.IsResponseSignMandatory)
                        requestResponseSettingHandler.Sign(requestResponse.EsbResponseMessage, SystemSettings.PrivateKey);
                }
                await SendResponseToClient(requestResponse, context);
                requestResponse.OutComingHttpResponseBody = requestResponse.EsbResponseMessage.Content;
            }
            else
            {
                responseBody = await FormatResponse(context.Response);
                requestResponse.OutComingHttpResponseBody = responseBody;

                if (string.IsNullOrWhiteSpace(requestResponse.ResponseBody))
                    requestResponse.ResponseBody = responseBody;
            }

            if (requestResponse.HttpRequestCallType == HttpRequestCallType.AsyncCall)
            {
                var response = CreateAsyncResponse(requestResponse.RequestBodyBytes.ConvertToString(), requestResponse.ResponseBody);
                await requestManager.UpdateAsyncRequest(requestResponse, response);
            }
            else if (requestResponse.HttpRequestCallType == HttpRequestCallType.AsyncInquiry)
            {
                string reqBody = requestResponse.RequestBodyBytes.ConvertToString();
                //var response = CreateAsyncInquiryResponse(reqBody, requestResponse.ResponseBody);
                await requestManager.UpdateAsyncInquiry(requestResponse, (await FormatResponse(context.Response)), reqBody);
            }

            //requestResponse.OutComingHttpResponseBody = string.IsNullOrEmpty(requestResponse.OutComingHttpResponseBody) ? responseBody : requestResponse.OutComingHttpResponseBody;
            //context.SetRequestResponse(requestResponse);
        }

        public string CreateAsyncResponse(string request, string response)
        {
            List<TransactionModel> transactionModels = new List<TransactionModel>();
            if (request.StartsWith('['))
            {
                var requestObjects = request.JsonDeserialize<object[]>();
                foreach (var item in requestObjects)
                {
                    var transactionModel = item.ToString().JsonDeserialize<TransactionModel>();
                    transactionModels.Add(transactionModel);
                }
            }
            else
                transactionModels.Add(request.JsonDeserialize<TransactionModel>());


            var responseModel = response.JsonDeserialize<EsbResponseModel>();
            if (responseModel.ResultData != null && responseModel.ResultData.ToString().StartsWith('['))
            {
                var responseObjects = responseModel.ResultData.ToString().JsonDeserialize<List<TransactionResultModel>>();
                for (int i = 0; i < responseObjects.Count; i++)
                {
                    if (string.IsNullOrEmpty(responseObjects[i].TransactionId))
                        responseObjects[i].TransactionId = transactionModels[i].TransactionId;
                }
                responseModel.ResultData = responseObjects;
            }
            else
            {
                var responseObject = response.JsonDeserialize<TransactionResultModel>();
                if (string.IsNullOrEmpty(responseObject.TransactionId))
                    responseObject.TransactionId = transactionModels[0].TransactionId;
                responseModel.ResultData = responseObject;
            }

            return responseModel.ToSafeJson();
        }

        public string CreateAsyncInquiryResponse(string request, string response)
        {
            List<TransactionModel> transactionModels = new List<TransactionModel>();
            if (request.StartsWith('['))
            {
                var requestObjects = request.JsonDeserialize<object[]>();
                foreach (var item in requestObjects)
                {
                    var transactionModel = item.ToString().JsonDeserialize<TransactionModel>();
                    transactionModels.Add(transactionModel);
                }
            }
            else
                transactionModels.Add(request.JsonDeserialize<TransactionModel>());


            var responseModel = response.JsonDeserialize<EsbResponseModel>();
            if (responseModel.ResultData != null && responseModel.ResultData.ToString().StartsWith('['))
            {
                var responseObjects = responseModel.ResultData.ToString().JsonDeserialize<List<TransactionResultModel>>();
                for (int i = 0; i < responseObjects.Count; i++)
                {
                    if (string.IsNullOrEmpty(responseObjects[i].TransactionId))
                        responseObjects[i].TransactionId = transactionModels[i].TransactionId;
                }
                responseModel.ResultData = responseObjects;
            }
            else
            {
                var responseObject = response.JsonDeserialize<TransactionResultModel>();
                if (string.IsNullOrEmpty(responseObject.TransactionId))
                    responseObject.TransactionId = transactionModels[0].TransactionId;
                responseModel.ResultData = responseObject;
            }

            return responseModel.ToSafeJson();
        }

        private async Task<string> FormatResponse(Response response)
        {
            //We need to read the response stream from the beginning...
            //response.Body.Seek(0, SeekOrigin.Begin);

            // string text = await new StreamReader(response.Body).ReadToEndAsync();
            string text = Encoding.UTF8.GetString(response.Body);
            //We need to reset the reader for the response so that the client can read it.
            // response.Body.Seek(0, SeekOrigin.Begin);

            return text;
        }

        private async Task SendResponseToClient(RequestResponseModel requestResponse, RequestContext context)
        {
            context.Response.ContentType = !string.IsNullOrWhiteSpace(requestResponse.EsbResponseMessage.ContentType) ? requestResponse.EsbResponseMessage.ContentType : context.Request.ContentType;

            context.Response.StatusCode = requestResponse.EsbResponseMessage.HttpStatusCode;
            if (requestResponse.EsbResponseMessage.Headers != null && requestResponse.EsbResponseMessage.Headers.Any())
                foreach (var item in requestResponse.EsbResponseMessage.Headers)
                    if (context.Response.Headers.Any(a => a.Key == item.Key))
                        context.Response.Headers[item.Key] = item.Value;
                    else
                        context.Response.Headers.TryAdd(item.Key, item.Value);

            if (requestResponse?.Module?.RequestModuleApi?.ShowSystemResponseHeaders == true)
                context.Response.Headers[Constants.Header.ResponseSchema] = Constants.ResponseSchema.Endpoint;

            await ReWriteResponse(context, requestResponse, requestResponse.EsbResponseMessage.Content);

        }

        private async Task ReWriteResponse(RequestContext context, RequestResponseModel requestResponse, string content)
        {
            try
            {
                var httpResponse = context.Response;
                if (requestResponse.ContentType.ToLower().Contains("xml") ||
                   requestResponse.ContentType.ToLower().Contains("json"))
                    httpResponse.ContentType = requestResponse.ContentType;

                var resStream = await new StringContent(content.ToSafeString()).ReadAsStreamAsync();
                httpResponse.ContentLength = resStream.Length;
                httpResponse.Body = content.ToSafeString().ConvertToBytes();

            }
            catch (Exception x)
            {
                Console.WriteLine(x);
                throw;
            }
        }

        private async Task ReWriteHttpResponse(HttpContext context, RequestResponseModel requestResponse, Stream resBody, string content)
        {
            try
            {
                var httpResponse = context.Response;
                httpResponse.ContentType = requestResponse.ContentType;
                var resStream = await new StringContent(content).ReadAsStreamAsync();
                httpResponse.ContentLength = resStream.Length;
                await resStream.CopyToAsync(resBody);
                httpResponse.Body = resBody;
                requestResponse.OutComingHttpResponseBody = content;

            }
            catch (Exception x)
            {
                Console.WriteLine(x);
                throw;
            }
        }



    }

    internal class TransactionModel
    {
        public string TransactionId { get; set; }
    }

    internal class TransactionResultModel
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string TransactionId { get; set; }
    }
}
