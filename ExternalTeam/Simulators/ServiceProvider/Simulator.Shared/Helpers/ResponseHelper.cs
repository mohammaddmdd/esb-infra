using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Simulator.Shared.Extensions;
using Newtonsoft.Json;
using Simulator.Shared.Enums;
using Microsoft.Extensions.Logging;
using Simulator.Shared.Models.EntityModels;
using Simulator.Shared.Interfaces;
using Simulator.Shared.Models.CacheModels;
using Simulator.Shared.Models.ContextModels;
using System.Text;
using System.Linq;

namespace Simulator.Shared.Helpers
{
    public class ResponseHelper : IResponseHelper
    {
        private readonly ILogger _logger;

        public ResponseHelper(ILogger<ResponseHelper> logger)
        {
            _logger = logger;
        }

        public async Task SetOutPut(RequestContext httpContext, Scenario service)
        {
            if (service == null)
            {
                SetFailedResponse(httpContext, message: "Input not simulated");
                _logger.SimulatedContent($"Scenario is null");
                return;
            }

            httpContext.Response.ContentType = service.ContentType;
            httpContext.Response.StatusCode = (int)service.HttpStatusCode;
            if (service.HttpStatusCode == HttpStatusCode.RequestTimeout)
                await Task.Delay(300000);

            var responseHeader = !string.IsNullOrWhiteSpace(service.ResponseHeader) ? JsonConvert.DeserializeObject<Dictionary<string, string>>(service.ResponseHeader) : new Dictionary<string, string>();

            await SetResponseHeader(httpContext, responseHeader);
            _logger.SimulatorOutputResponse($"Simulated response content type is :'{service.ContentType}'");
            _logger.SimulatorOutputResponse($"Simulated response StatusCode is :'{service.HttpStatusCode}'");
            _logger.SimulatorOutputResponse($"Simulated response Body is :'{service.ResponseBody}'");
            _logger.SimulatorOutputResponse($"Simulated response Header is :'{service.ResponseHeader}'");
            var response = await SetResponseBody(service.ResponseBody);
            httpContext.Response.Body = response.ToBytes();
        }

        public async Task SetOutPut(RequestContext httpContext, CacheScenario service)
        {
            await SetOutPut(httpContext, service.ToEntity());
        }

        public async Task SetOutPut(RequestContext httpContext, CacheCondition service)
        {
            if (service == null)
            {
                SetFailedResponse(httpContext, message: "Input not simulated");
                _logger.SimulatedContent($"Scenario is null");
                return;
            }

            httpContext.Response.ContentType = service.ScenarioContentType;
            httpContext.Response.StatusCode = (int)service.ScenarioHttpStatusCode;
            if (service.ScenarioHttpStatusCode == HttpStatusCode.RequestTimeout)
                await Task.Delay(300000);

            var responseHeader = !string.IsNullOrWhiteSpace(service.ScenarioResponseHeader) ? JsonConvert.DeserializeObject<Dictionary<string, string>>(service.ScenarioResponseHeader) : new Dictionary<string, string>();

            await SetResponseHeader(httpContext, responseHeader);
            _logger.SimulatorOutputResponse($"Simulated response content type is :'{service.ScenarioContentType}'");
            _logger.SimulatorOutputResponse($"Simulated response StatusCode is :'{service.ScenarioHttpStatusCode}'");
            _logger.SimulatorOutputResponse($"Simulated response Body is :'{service.ScenarioResponseBody}'");
            _logger.SimulatorOutputResponse($"Simulated response Header is :'{service.ScenarioResponseHeader}'");
            var response = await SetResponseBody(service.ScenarioResponseBody);
            httpContext.Response.Body = response.ToBytes();
        }

        public async Task SetOutPut(RequestContext httpContext, ModuleApi api)
        {
            Dictionary<string, string> responseHeader = null;
            var body = string.Empty;
            switch (api.ExecuteMode)
            {
                case ExecuteMode.Success:
                    httpContext.Response.StatusCode = (int)api.SuccessHttpStatusCode;
                    responseHeader = !string.IsNullOrWhiteSpace(api.SuccessHeaders) ? JsonConvert.DeserializeObject<Dictionary<string, string>>(api.SuccessHeaders) : new Dictionary<string, string>();
                    body = await SetResponseBody(api.SuccessBody);
                    httpContext.Response.Body = body.ToBytes();
                    break;
                case ExecuteMode.Failed:
                    httpContext.Response.StatusCode = (int)api.FailedHttpStatusCode;
                    responseHeader = !string.IsNullOrWhiteSpace(api.FailedHeaders) ? JsonConvert.DeserializeObject<Dictionary<string, string>>(api.FailedHeaders) : new Dictionary<string, string>();
                    body = await SetResponseBody(api.FailedBody);
                    httpContext.Response.Body = body.ToBytes();
                    break;
                case ExecuteMode.Timeout:
                    httpContext.Response.StatusCode = (int)HttpStatusCode.RequestTimeout;
                    responseHeader = new Dictionary<string, string>();
                    await Task.Delay(api.TimeOut ?? 0);
                    //body = "Request Timeout"; 
                    httpContext.Response.StatusCode = 408;
                    httpContext.Response.Body = string.Empty.ToBytes();
                    break;
                case ExecuteMode.Random:
                    var values = Enum.GetValues(typeof(RestrictExecuteMode));
                    responseHeader = new Dictionary<string, string>();
                    api.ExecuteMode = (ExecuteMode)values.GetValue(new Random().Next(values.Length));
                    await SetOutPut(httpContext, api);
                    break;
                default:
                    httpContext.Response.StatusCode = (int)HttpStatusCode.NotFound;
                    httpContext.Response.ContentType = "application/json";
                    httpContext.Response.Body = "Service is not simulated".ToBytes();
                    break;
            }

            httpContext.Response.ContentType = api.ContentType;

            _logger.SimulatorOutputResponse($"Simulated response content type is :'{api.ContentType}'");
            _logger.SimulatorOutputResponse($"Simulated response StatusCode is :'{httpContext.Response.StatusCode}'");

            await SetResponseHeader(httpContext, responseHeader);
            await SetResponseHeader(httpContext, responseHeader);

            //httpContext.Response.Body = body.ToBytes();
        }

        public void SetFailedResponse(RequestContext httpContext, HttpStatusCode statusCode = HttpStatusCode.NotFound, string message = "Service is not simulated")
        {
            httpContext.Response.StatusCode = (int)statusCode;
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.Body = Encoding.UTF8.GetBytes(message);
            _logger.SimulatorOutputResponse($"Simulated failed response Body is '{message}'");
        }

        #region PrivateMethods

        private Task<string> SetResponseBody(string body)
        {
            return Task.Run(() =>
            {
                var responseBody = body?
                    .ReplaceDatetimePersian()
                    .ReplaceDatetime()
                    .ReplaceGuid()
                    .ReplaceAddedDatetimePersian()
                    .ReplaceAddedDatetime()
                    .ReplaceGuid()
                    .ReplaceRandomInt()
                    .ReplaceRandomString()
                    .ReplaceUniqueInt()
                    .ReplaceUniquelong() ?? string.Empty;

                _logger.SimulatorOutputResponse($"Simulated response Body is '{responseBody}'");

                return responseBody;
            });
        }

        private Task SetResponseHeader(RequestContext httpContext, Dictionary<string, string> responseHeader)
        {
            return Task.Run(() =>
            {
                foreach (var item in responseHeader)
                {
                    var value = item.Value
                        .ReplaceDatetimePersian()
                        .ReplaceDatetime()
                        .ReplaceGuid()
                        .ReplaceAddedDatetimePersian()
                        .ReplaceAddedDatetime()
                        .ReplaceGuid()
                        .ReplaceRandomInt()
                        .ReplaceRandomString()
                        .ReplaceUniqueInt()
                        .ReplaceUniquelong();

                    if (httpContext.Response.Headers.ContainsKey(item.Key))
                        httpContext.Response.Headers[item.Key] = value;
                    else
                        httpContext.Response.Headers.Add(item.Key, value);

                    _logger.SimulatorOutputResponse($"Simulated response Header is '{JsonConvert.SerializeObject(httpContext.Response.Headers)}'");
                }
            });
        }

        #endregion
    }
}