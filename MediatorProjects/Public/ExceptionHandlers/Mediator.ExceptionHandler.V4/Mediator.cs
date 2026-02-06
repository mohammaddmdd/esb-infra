using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using System.Net;
using System.Net.Http;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.ExceptionHandler.V4
{
    /// <summary>
    /// CIF
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response,IRequestManager requestManager, ILogger logger)
        {
            logger.LogInformation("Try to handle Exception V4");

            logger.LogWarning(exception, exception.Message);
            Message resultMessage;
            string message = string.Empty;
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    message = GenerateJsonSerializationException(exception);
                    resultMessage = await requestManager.GetResultMessageByRsCode(1038);
                    break;
                case MediatorException _mediatorException:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    resultMessage = await requestManager.GetResultMessageByRsCode(_mediatorException.RsCode);
                    break;
                case ASManagerGateException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    message = ((FinxException)exception)?.Data["errorMessage"].ToSafeString();
                    resultMessage = await requestManager.GetResultMessageByRsCode(1038);
                    break;
                case SepahGateException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    message = ((FinxException)exception)?.Data["ErrorMessage"].ToSafeString();
                    resultMessage = await requestManager.GetResultMessageByRsCode(1038);
                    break;
                case ServiceBusClientException ex:
                    response.HttpStatusCode = ex.HttpStatusCode;
                    resultMessage = await requestManager.GetResultMessageByTitle(ex.ExceptionMessage?.UserMessageName);
                    break;
                case FinxException finxException:
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    resultMessage =
                        await requestManager.GetResultMessageByTitle(finxException?.ExceptionMessage?.UserMessageName);
                    break;
                //case DbEntityValidationException dbEntityValidationException:
                //    logger.LogError(exception, exception.Message);

                //    response.HttpStatusCode = HttpStatusCode.BadRequest;
                //    var validationErrors = dbEntityValidationException.EntityValidationErrors;
                //    var errorMessage = new StringBuilder();
                //    if (validationErrors != null && validationErrors.Any())
                //    {
                //        foreach (DbEntityValidationResult dbEntityValidationResult in validationErrors)
                //            errorMessage.Append(
                //                $"field {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.PropertyName} raised error {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.ErrorMessage}");

                //        logger?.LogWarning(errorMessage.ToString());
                //    }

                //    resultMessage = await requestManager.GetResultMessageByRsCode(1038);
                //    break;
                case HttpRequestException _:
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    resultMessage = await requestManager.GetResultMessageByRsCode(805);
                    break;
                default:
                    logger.LogError(exception, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    break;
            }

            response.Headers["Content-Type"] = "text/xml; charset=utf-8";
            response.ContentType = "text/xml; charset=utf-8";
            message = CreateMessage(string.IsNullOrEmpty(message) ? resultMessage.FaMessage : message);
            response.Body = message;
            logger?.LogWarning(exception, $"Res: {message}, StatusCode: {response.HttpStatusCode}");

        }
        private string CreateMessage(string message)
        {
            return $@"<S:Envelope xmlns:S=""http://schemas.xmlsoap.org/soap/envelope/"">
                           <S:Header>
                              <WorkContext xmlns=""http://oracle.com/weblogic/soap/workarea/"">rO0ABXdiACN3ZWJsb2dpYy5hcHAuTWVyY2hhbnRXZWJTZXJ2aWNlX2VhcgAAANYAAAAjd2VibG9naWMud29ya2FyZWEuU3RyaW5nV29ya0NvbnRleHQADlYxMzk4MTAxOC4zMDAwAAA=</WorkContext>
                           </S:Header>
                           <S:Body>
                              <ns0:Fault xmlns:ns1=""http://www.w3.org/2003/05/soap-envelope"" xmlns:ns0=""http://schemas.xmlsoap.org/soap/envelope/"">
                                 <faultcode>ns0:Server</faultcode>
                                 <faultstring>com.sepah.entities.model.GateException</faultstring>
                                 <detail>
                                    <ns0:GateException xmlns:ns0=""http://ws.sepah.com/"">
                                       <description>{message}</description>
                                       <errorCode>UNSUCCESSFUL</errorCode>
                                       <exceptionDate>{DateTime.Now.ToSepahDate()}</exceptionDate>
                                         <exceptionTime>{DateTime.Now.ToSepahTime()}</exceptionTime>
                                    </ns0:GateException>
                                 </detail>
                              </ns0:Fault>
                           </S:Body>
                        </S:Envelope>";
        }

        private void GenerateLogMessage(Message resultMessage, int statusCode, ILogger logger)
        {
            var rsCode = resultMessage?.RsCode ?? 0;
            var message = resultMessage?.FaMessage ?? "";

            logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", statusCode, message, rsCode);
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
