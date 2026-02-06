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
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Handler.ExceptionHandler
{
    /// <summary>
    /// ClientInfo
    /// </summary>
    class ExceptionHandlerVer05 : IExceptionHandlerVer5
    {
        private readonly ILogger _logger;
        private readonly IRequestManager _requestManager;
        public ExceptionHandlerVer05(IRequestManager requestManager, ILogger<ExceptionHandlerVer05> logger)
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
            _logger.LogError(exception, exception.Message);
            Message resultMessage;
            string message = string.Empty;
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    message = GenerateJsonSerializationException(exception);
                    resultMessage = await _requestManager.GetResultMessageByRsCode(1038);
                    break;
                case MediatorException _mediatorException:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    resultMessage = await _requestManager.GetResultMessageByRsCode(_mediatorException.RsCode);
                    break;
                case ASManagerGateException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    message = ((FinxException)exception)?.Data["errorMessage"].ToSafeString();
                    resultMessage = await _requestManager.GetResultMessageByRsCode(1038);
                    break;
                case SepahGateException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    message = ((FinxException)exception)?.Data["ErrorMessage"].ToSafeString();
                    resultMessage = await _requestManager.GetResultMessageByRsCode(1038);
                    break;
                case ServiceBusClientException ex:
                    response.HttpStatusCode = ex.HttpStatusCode;
                    resultMessage = await _requestManager.GetResultMessageByTitle(ex.ExceptionMessage?.UserMessageName);
                    break;
                case FinxException finxException:
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    resultMessage = await _requestManager.GetResultMessageByTitle(finxException?.ExceptionMessage?.UserMessageName);
                    break;
                case DbEntityValidationException dbEntityValidationException:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    var validationErrors = dbEntityValidationException.EntityValidationErrors;
                    var errorMessage = new StringBuilder();
                    if (validationErrors != null && validationErrors.Any())
                    {
                        foreach (DbEntityValidationResult dbEntityValidationResult in validationErrors)
                            errorMessage.Append($"field {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.PropertyName} raised error {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.ErrorMessage}");

                        _logger?.LogWarning(errorMessage.ToString());
                    }
                    resultMessage = await _requestManager.GetResultMessageByRsCode(1038);
                    break;
                case HttpRequestException _:
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    resultMessage = await _requestManager.GetResultMessageByRsCode(805);
                    break;
                default:
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await _requestManager.GetResultMessageByRsCode(0);
                    break;
            }

            GenerateLogMessage(resultMessage, (int)response.HttpStatusCode);
            response.Headers["Content-Type"] = "text/xml; charset=utf-8";
            response.ContentType = "text/xml; charset=utf-8";
            message = CreateMessage(string.IsNullOrEmpty(message) ? resultMessage.FaMessage : message);
            response.Body = message;
        }

        private string CreateMessage(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                            <S:Header>
                               <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdpACx3ZWJsb2dpYy5hcHAuV2ViU2VydmljZUJyYW5jaEdhdGVBcHBsaWNhdGlvbgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADDEzOTcxMjE1LjI2MAAA</WorkContext>
                            </S:Header>
                              <S:Body>
                                <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                   <faultcode>ns0:Server</faultcode>
                                   <faultstring>entities.GateException</faultstring>
                                   <detail>
                                      <ns0:GateException xmlns:ns0=""http://ws/"">
                                         <description>{message}</description>
                                         <errorCode>12012</errorCode>
                                         <errorMessage>UNSUCCESSFUL</errorMessage>
                                         <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{ DateTime.Now.ToSepahTime() }</exceptionTime>
                                         <refId/>
                                      </ns0:GateException>
                                   </detail>
                                </ns0:Fault>
                             </S:Body>
                      </S:Envelope>";
        }

        private void GenerateLogMessage(Message resultMessage, int statusCode)
        {
            int rsCode = resultMessage?.RsCode ?? 0;
            string message = resultMessage?.FaMessage ?? "";

            _logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", statusCode, message, rsCode);
        }

        private string GenerateJsonSerializationException(Exception exception)
        {
            string errorMessage = string.Empty;
            if (exception.Data["JsonSerializationRequiredError"] is List<string> data && data.Any())
                errorMessage = $@"مقادیر ورودی ({string.Join(",", data)}) نامعتبر هستند.‏";

            return errorMessage;
        }

    }
}
