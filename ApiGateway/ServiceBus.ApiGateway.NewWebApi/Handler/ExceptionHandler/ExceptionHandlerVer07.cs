using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Interface;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.NewWebApi.Interface;

namespace ServiceBus.ApiGateway.NewWebApi.Handler.ExceptionHandler
{
    /// <summary>
    /// Standard
    /// </summary>
    public class ExceptionHandlerVer07 : IExceptionHandlerVer7
    {
        private readonly ILogger _logger;
        private readonly IRequestManager _requestManager;
        public ExceptionHandlerVer07(IRequestManager requestManager, ILogger<ExceptionHandlerVer07> logger)
        {
            _requestManager = requestManager;
            _logger = logger;
        }

        public async Task HandleExceptionAndWriteResponseAsync(HttpContext context, Exception exception)
        {
            var response = new ExceptionHandlerResponse
            {
                HttpStatusCode = (HttpStatusCode)context.Response.StatusCode,
                ContentType = context.Response.ContentType
            };
            await HandleExceptionAndFillResponse(exception, response);
            context.Response.ContentType = response.ContentType;
            context.Response.StatusCode = (int)response.HttpStatusCode;
            foreach (var responseHeader in response.Headers)
            {
                if (context.Response.Headers.ContainsKey(responseHeader.Key))
                    context.Response.Headers[responseHeader.Key] = responseHeader.Value;
                else context.Response.Headers.Add(responseHeader.Key, responseHeader.Value);
            }
            await context.Response.WriteAsync(response.Body);
        }

        public async Task HandleExceptionAndFillResponse(Exception exception, ExceptionHandlerResponse response)
        {

            Message resultMessage;
            response.Headers[Core.Business.Constants.Header.ResponseSchema] = Core.Business.Constants.ResponseSchema.ESB;

            switch (exception)
            {
                case JsonSerializationException _:
                    _logger?.LogError(exception.Message, exception);
                    await GenerateJsonSerializationException(response, _logger, exception);
                    break;
                case MediatorException _mediatorException:
                    _logger?.LogWarning(_mediatorException.Message, _mediatorException);
                    _logger?.LogWarning(_mediatorException.ToJson());
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    resultMessage = await _requestManager.GetResultMessageByRsCode(_mediatorException.RsCode);
                    response.ContentType = "application/json";
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, _mediatorException.ErrorList);
                    break;
                case SepahGateException _:
                    GenerateSepahGateException(response, exception);
                    break;
                case ASManagerGateException _:
                    GenerateAsManagerException(response, exception);
                    break;
                case ServiceBusClientException ex:
                    _logger?.LogWarning(exception.Message, ex);
                    response.HttpStatusCode = ex.HttpStatusCode;
                    var uMessageName = ex.ExceptionMessage.UserMessageName;
                    resultMessage = await _requestManager.GetResultMessageByTitle(uMessageName);
                    response.ContentType = "application/json";
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode);
                    break;
                case FinxException finxException:
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        _logger?.LogWarning(exception.Message, finxException);
                    else
                        _logger?.LogError(exception.Message, finxException);
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    var userMessageName = finxException.ExceptionMessage.UserMessageName;
                    resultMessage = await _requestManager.GetResultMessageByTitle(userMessageName);
                    response.ContentType = "application/json";
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode);
                    break;
                case DbEntityValidationException dbEntityValidationException:
                    var validationErrors = dbEntityValidationException.EntityValidationErrors;
                    StringBuilder errorMessage = new StringBuilder();
                    if (validationErrors != null && validationErrors.Any())
                    {
                        foreach (DbEntityValidationResult dbEntityValidationResult in validationErrors)
                            errorMessage.Append($"field {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.PropertyName} raised error {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.ErrorMessage}");

                        var systemMessage = await _requestManager.GetResultMessageByRsCode(1038);
                        var message = new Message
                        {
                            RsCode = 1038,
                            FaMessage = systemMessage.FaMessage,
                            EnMessage = systemMessage.EnMessage,
                            Title = "DbEntityValidationException"
                        };

                        _logger?.LogWarning(errorMessage.ToString());
                        response.HttpStatusCode = HttpStatusCode.BadRequest;
                        response.ContentType = "application/json";
                        response.Body = await GenerateLogMessage(message, response.HttpStatusCode);
                    }
                    break;
                case HttpRequestException _:
                    response.ContentType = "application/json";
                    _logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    response.Body = FinxResult("خطا در برقراری ارتباط با سرویس", "null", "API_503", (int)HttpStatusCode.ServiceUnavailable);
                    break;
                default:
                    response.ContentType = "application/json";
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await _requestManager.GetResultMessageByRsCode(0);
                    _logger.LogError(exception, exception.Message);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode);
                    break;
            }

        }

        private async Task<string> GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode, List<ErrorItem> errorList = null)
        {
            var rsCode = resultMessage?.RsCode ?? 0;
            var message = resultMessage?.FaMessage ?? "";

            _logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", (int)statusCode, message, rsCode);

            if (errorList == null)
                return new
                {
                    RsCode = rsCode,
                    Message = message,
                    IsSuccess = false
                }.ToJson();

            foreach (var error in errorList)
                error.Desc = string.IsNullOrWhiteSpace(error.Desc)
                    ? (await _requestManager.GetResultMessageByRsCode(error.Code)).FaMessage
                    : error.Desc;

            return new
            {
                RsCode = rsCode,
                Message = message,
                IsSuccess = false,
                ErrorList = errorList.Select(a => new
                {
                    a.Code,
                    a.Desc,
                    a.ParamName,
                    a.ParamPath
                })
            }.ToJson();

        }

        protected async Task GenerateJsonSerializationException(ExceptionHandlerResponse response, ILogger logger, Exception exception)
        {
            response.HttpStatusCode = HttpStatusCode.BadRequest;

            var systemMessage = await _requestManager.GetResultMessageByRsCode(1038);
            var message = new Message
            {
                RsCode = 1038,
                FaMessage = systemMessage.FaMessage,
                EnMessage = systemMessage.EnMessage,
                Title = "JsonSerializationError"
            };
            response.ContentType = "application/json";
            response.Body = await GenerateLogMessage(message, response.HttpStatusCode);
        }

        private string FinxResult(string message, string data, string messageCode, int statusCode)
        {
            if (statusCode == (int)HttpStatusCode.Unauthorized)
                _logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", statusCode, message, messageCode);
            else
                _logger?.LogInformation("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", statusCode, message, messageCode);

            return $"{{{Environment.NewLine}\"message\": \"{message}\",{Environment.NewLine}\"data\": {data},{Environment.NewLine}\"messageCode\": \"{messageCode}\"{Environment.NewLine}}}";
        }

        private void GenerateSepahGateException(ExceptionHandlerResponse response, Exception exception)
        {
            var finxException = (FinxException)exception;
            string sepahGateExceptionString;
            var errorMessage = exception.Data["ErrorMessage"].ToSafeString();
            if (string.IsNullOrWhiteSpace(errorMessage))
            {
                var strBuilder = new StringBuilder();
                strBuilder.Append(@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                      <S:Header>
                                        <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXoAAAHFABp3ZWJsb2dpYy5hcHAuQVNBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwNDMxLjM3MAAhd2VibG9naWMuYXBwLkFTTWFuYWdlckFwcGxpY2F0aW9uAAAA1gAAACN3ZWJsb2dpYy53b3JrYXJlYS5TdHJpbmdXb3JrQ29udGV4dAAMMTM5NzA4MTIuODYyABt3ZWJsb2dpYy5hcHAuQ0lGQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAwxMzk4MDIwOS41NDYAIndlYmxvZ2ljLmFwcC5Mb2dTZXJ2aWNlQXBwbGljYXRpb24AAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AAsxMzk3MTAwMi43NgAjd2VibG9naWMuYXBwLk1lcmNoYW50V2ViU2VydmljZV9lYXIAAADWAAAAI3dlYmxvZ2ljLndvcmthcmVhLlN0cmluZ1dvcmtDb250ZXh0AA5WMTM5NzEwMDUuMTAwMAAA</WorkContext>
                                      </S:Header>
                                      <S:Body>
                                        <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                          <faultcode>ns0:Server</faultcode>
                                          <faultstring>com.sepah.entities.model.GateException</faultstring>
                                          <detail>
                                            <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">");

                strBuilder.Append(GetExceptionExtraTags(finxException.Data, "ErrorCode", "StatusCode"));

                strBuilder.Append(@"</ns0:GateException>
                                          </detail>
                                        </ns0:Fault>
                                      </S:Body>
                                    </S:Envelope>");

                sepahGateExceptionString = strBuilder.ToString();
            }
            else
                sepahGateExceptionString = errorMessage;

            response.Headers["Content-Type"] = "text/xml; charset=utf-8";
            response.ContentType = "text/xml; charset=utf-8";
            response.HttpStatusCode = HttpStatusCode.OK;
            response.Body = sepahGateExceptionString;
        }

        private void GenerateAsManagerException(ExceptionHandlerResponse response, Exception exception)
        {
            var finixException = (FinxException)exception;
            var strBuilder = new StringBuilder();
            strBuilder.Append(@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                                  <S:Header>
                                    <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTgwODIwLjMxNAAA</WorkContext>
                                  </S:Header>
                                  <S:Body>
                                    <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                      <faultcode>ns0:Server</faultcode>
                                      <faultstring>entities.GateException</faultstring>
                                      <detail>
                                         <ns0:GateException xmlns:ns0=""http://ws/"">");

            strBuilder.Append(GetExceptionExtraTags(finixException.Data));

            strBuilder.Append(@"          <refId/>
                                        </ns0:GateException>
                                          </detail>
                                        </ns0:Fault>
                                      </S:Body>
                                    </S:Envelope>");

            var sepahGateExceptionString = strBuilder.ToString();
            response.Headers["Content-Type"] = "text/xml; charset=utf-8";
            response.ContentType = "text/xml; charset=utf-8";
            response.HttpStatusCode = HttpStatusCode.OK;
            response.Body = sepahGateExceptionString;
        }

        private string GetExceptionExtraTags(IEnumerable data, params string[] tagsBlackList)
        {
            return data.Cast<DictionaryEntry>()
                .Where(entry => tagsBlackList.Length == 0 || tagsBlackList.All(a => a != entry.Key.ToSafeString()))
                .Select(a => string.IsNullOrWhiteSpace(a.Value.ToSafeString()) ?
                    $" <{a.Key}/>" :
                    $" <{a.Key}>{a.Value}</{a.Key}>")
                .Aggregate((a, b) => a + "\n" + b);
        }
    }
}
