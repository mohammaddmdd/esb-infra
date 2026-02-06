using System;
using System.Collections;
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

namespace Mediator.ExceptionHandler.V1
{
    /// <summary>
    /// Default
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V1");

            switch (exception)
            {
                //case ClientAuthenticationException _:
                //    var methodType = context.GetHttpMethodType();
                //    //ModuleModel module = await requestManager.CheckRouting(methodType, context);
                //    //if (module.Name == "") { }
                //    break;
                case JsonSerializationException _:
                    response.ContentType = "application/json";
                    //await GenerateJsonSerializationException(context, logger, exception);
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.Body = FinxResult("اطلاعات ورودي اشتباه مي باشد", "null", "API_400", HttpStatusCode.BadRequest, logger);
                    break;
                case MediatorException mediatorException:
                    logger?.LogWarning(mediatorException, mediatorException.Message);
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    var resultMessage = await requestManager.GetResultMessageByRsCode(mediatorException.RsCode);
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(resultMessage, response.HttpStatusCode, logger);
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
                    logger.LogWarning(fException, args.Message, args.InnerException, args.StackTrace);
                    if (!fException.IsLogged)
                        logger?.LogWarning(fException, args.Message, args);
                    response.HttpStatusCode = fException.HttpStatusCode;
                    response.Body = FinxResult(fException.ExceptionMessage.UserMessage, "null",
                        fException.ExceptionMessage.ErrorCode, response.HttpStatusCode, logger);
                    break;
                case FinxException args:
                    response.ContentType = "application/json";
                    var finxException = args;
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        logger.LogWarning(exception, args.Message, args.InnerException, args.StackTrace);
                    else
                        logger.LogError(exception, args.Message, args.InnerException, args.StackTrace);
                    if (!finxException.IsLogged)
                    {
                        if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                            logger?.LogWarning(finxException, args.Message, args);
                        else
                            logger?.LogError(finxException, args.Message, args);
                    }
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    response.Body = FinxResult(finxException.ExceptionMessage.UserMessage, "null",
                        finxException.ExceptionMessage.ErrorCode, response.HttpStatusCode, logger);
                    break;
                case OperationCanceledException _:
                    logger?.LogError(exception, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.Body = FinxResult("Cancelled", "null", "API_499", response.HttpStatusCode, logger);
                    break;
                case HttpRequestException _:
                    response.ContentType = "application/json";
                    logger?.LogWarning(exception, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    response.Body = FinxResult("خطا در برقراری ارتباط با سرویس", "null", "API_503", response.HttpStatusCode, logger);
                    break;
                default:
                    response.ContentType = "application/json";
                    logger?.LogError(exception, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    response.Body = FinxResult("Unknown", "null", "API_500", response.HttpStatusCode, logger);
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
        private string FinxResult(string message, string data, string messageCode, HttpStatusCode statusCode, ILogger logger)
        {
            if (statusCode == HttpStatusCode.Unauthorized)
                logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", (int)statusCode, message, messageCode);
            else
                logger?.LogInformation("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", (int)statusCode, message, messageCode);

            return $"{{{Environment.NewLine}\"message\": \"{message}\",{Environment.NewLine}\"data\": {data},{Environment.NewLine}\"messageCode\": \"{messageCode}\"{Environment.NewLine}}}";
        }
        private string GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode, ILogger logger)
        {
            int rsCode = resultMessage?.RsCode ?? 0;
            string message = resultMessage?.FaMessage ?? "";

            var res = new
            {
                RsCode = rsCode,
                Message = message,
                IsSuccess = false
            }.ToJson();

            logger?.LogWarning($"Res: {res}, StatusCode: {statusCode}");

            return res;
        }

    }
}
