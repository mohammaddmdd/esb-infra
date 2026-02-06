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
using System;
using System.Collections;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Handler.ExceptionHandler
{
    public class ExceptionHandlerVer01 : IExceptionHandlerVer1
    {
        private readonly ILogger _logger;
        private readonly IRequestManager _requestManager;
        public ExceptionHandlerVer01(IRequestManager requestManager, ILogger<ExceptionHandlerVer01> logger)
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
            response.Headers[Core.Business.Constants.Header.ResponseSchema] = Core.Business.Constants.ResponseSchema.ESB;

            switch (exception)
            {
                //case ClientAuthenticationException _:
                //    var methodType = context.GetHttpMethodType();
                //    //ModuleModel module = await _requestManager.CheckRouting(methodType, context);
                //    //if (module.Name == "") { }
                //    break;
                case JsonSerializationException _:
                    _logger?.LogError(exception.Message, exception);
                    response.ContentType = "application/json";
                    //await GenerateJsonSerializationException(context, _logger, exception);
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.Body = FinxResult("اطلاعات ورودي اشتباه مي باشد", "null", "API_400", HttpStatusCode.BadRequest);
                    break;
                case MediatorException mediatorException:
                    _logger?.LogWarning(mediatorException.Message, mediatorException);
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    var resultMessage = await _requestManager.GetResultMessageByRsCode(mediatorException.RsCode);
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(resultMessage, response.HttpStatusCode);
                    break;
                case SepahGateException _:
                    GenerateSepahGateException(response, exception);
                    break;
                case ASManagerGateException _:
                    GenerateAsManagerException(response, exception);
                    break;
                case ServiceBusClientException args:
                    response.ContentType = "application/json";
                    var fException = args;
                    _logger.LogWarning(args.Message, args.InnerException, args.StackTrace);
                    if (!fException.IsLogged)
                        _logger?.LogWarning(args.Message, args);
                    response.HttpStatusCode = fException.HttpStatusCode;
                    response.Body = FinxResult(fException.ExceptionMessage.UserMessage, "null",
                        fException.ExceptionMessage.ErrorCode, response.HttpStatusCode);
                    break;
                case FinxException args:
                    response.ContentType = "application/json";
                    var finxException = args;
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        _logger.LogWarning(args.Message, args.InnerException, args.StackTrace);
                    else
                        _logger.LogError(args.Message, args.InnerException, args.StackTrace);
                    if (!finxException.IsLogged)
                    {
                        if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                            _logger?.LogWarning(args.Message, args);
                        else
                            _logger?.LogError(args.Message, args);
                    }
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    response.Body = FinxResult(finxException.ExceptionMessage.UserMessage, "null",
                        finxException.ExceptionMessage.ErrorCode, response.HttpStatusCode);
                    break;
                case OperationCanceledException _:
                    _logger?.LogError(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.Body = FinxResult("Cancelled", "null", "API_499", response.HttpStatusCode);
                    break;
                case HttpRequestException _:
                    response.ContentType = "application/json";
                    _logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    response.Body = FinxResult("خطا در برقراری ارتباط با سرویس", "null", "API_503", response.HttpStatusCode);
                    break;
                default:
                    response.ContentType = "application/json";
                    _logger?.LogError(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    response.Body = FinxResult("Unknown", "null", "API_500", response.HttpStatusCode);
                    break;
            }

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
        private string FinxResult(string message, string data, string messageCode, HttpStatusCode statusCode)
        {
            if (statusCode == HttpStatusCode.Unauthorized)
                _logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", (int)statusCode, message, messageCode);
            else
                _logger?.LogInformation("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", (int)statusCode, message, messageCode);

            return $"{{{Environment.NewLine}\"message\": \"{message}\",{Environment.NewLine}\"data\": {data},{Environment.NewLine}\"messageCode\": \"{messageCode}\"{Environment.NewLine}}}";
        }
        private string GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode)
        {
            int rsCode = resultMessage?.RsCode ?? 0;
            string message = resultMessage?.FaMessage ?? "";

            _logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}",
                (int)statusCode, message, rsCode);

            return new
            {
                RsCode = rsCode,
                Message = message,
                IsSuccess = false
            }.ToJson();

        }

    }
}
