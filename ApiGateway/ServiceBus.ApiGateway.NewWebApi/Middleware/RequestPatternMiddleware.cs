using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Business.Models;
using Polly;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;
using ServiceBus.ApiGateway.Core.Infra.Observability;
using System.Diagnostics;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    public class RequestPatternMiddleware
    {
        private readonly EsbRequestDelegate _next;
        private readonly ILogger _logger;

        public RequestPatternMiddleware(EsbRequestDelegate next, ILogger<RequestPatternMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(RequestContext requestContext, IRequestHandlerAsync requestHandlerAsync, IRequestHandlerSync requestHandlerSync, IRequestHandlerAsyncInquiry requestHandlerAsyncInquiry, IHeadersHandler headersHandler)
        {
			using var activity = ObservabilityHelper.AddToTrace("RequestPatternMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Low);
			
            var requestResponse = requestContext.GetRequestResponse();

            if (!requestContext.Request.BigRequest)
                ExtractArrayOfInput(requestResponse, requestContext);

            if (requestContext.ValidateHeaderByKeyValue(headersHandler, "AsyncInquiry", "true"))
            {
                var responseMessage = await requestHandlerAsyncInquiry.HandleAsyncInquiry(requestContext);
                responseMessage.ContentType = requestResponse.ContentType;

                requestResponse.EsbResponseMessage = responseMessage;
            }
            else if (requestResponse.IsRequestAsync && requestContext.ValidateHeaderByKeyValue(headersHandler, "AsyncRequest", "true"))
            {
                var responseMessage = await requestHandlerAsync.HandleAsync(requestContext);
                responseMessage.ContentType = requestResponse.ContentType;
                requestResponse.EsbResponseMessage = responseMessage;
                //requestContext.SetRequestResponse(requestResponse);
            }
            else
            {

                if (requestResponse.Module.RequestModuleApi.RunningStrategy != 0)
                {
                    await requestHandlerSync.HandleSync(requestContext);
                    if (!requestResponse.RequestBodyBytes.ConvertToString().Trim().StartsWith("["))
                        requestResponse.EsbResponseMessage.Content = requestResponse.EsbResponseMessage.Content.Trim().Trim('[').Trim(']');
                }
                else
                    await _next(requestContext);

            }
        }

        private void ExtractArrayOfInput(RequestResponseModel requestResponse, RequestContext requestContext)
        {
            if (requestResponse.Module.RequestModuleApi.RunningStrategy == 0)
                return;


            var requestBody = requestResponse.RequestBodyBytes?.ConvertToString();//Trim();
            var batchData = requestBody;
            if (requestResponse.RequestHeaders.ContainsKey("BatchInputField"))
            {
                var batchInputName = requestResponse.RequestHeaders["BatchInputField"][0];
                if (string.IsNullOrWhiteSpace(batchInputName))
                    throw new MediatorException($"Invalid BatchFieldHeader. Strategy: {requestResponse.Module.RequestModuleApi.RunningStrategy}, BatchInputField: {batchInputName}", 1038);

                var rootData = requestBody.JsonDeserialize<Dictionary<string, object>>();
                if (!rootData.ContainsKey(batchInputName))
                    throw new MediatorException($"Mismatch RunningStrategy and inputData. Strategy: {requestResponse.Module.RequestModuleApi.RunningStrategy}, BatchInputField: {batchInputName}", 1038);

                batchData = rootData[batchInputName].ToJson();
            }


            var inputArray = batchData.Trim().StartsWith("[") ? batchData.JsonDeserialize<object[]>() : new[] { batchData.JsonDeserialize<object>() };
            if (requestResponse.Module.RequestModuleApi.MaxCountInGroupServices > 0 && inputArray.Length > requestResponse.Module.RequestModuleApi.MaxCountInGroupServices)
                throw new MediatorException($"Batch Count: {inputArray.Length} is greater than MaxCountInGroupServices:{requestResponse.Module.RequestModuleApi.MaxCountInGroupServices}", 3065);

            if (inputArray.Length == 0)
                throw new MediatorException($"Batch is empty", 3065);

            requestContext.BatchRequestModel = new BatchRequestModel();
            requestContext.BatchRequestModel.InputArray = inputArray;
        }


    }
}
