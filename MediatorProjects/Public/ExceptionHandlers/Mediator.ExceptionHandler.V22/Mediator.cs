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
using System.Security.Authentication;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json.Linq;

namespace Mediator.ExceptionHandler.V22
{
    /// <summary>
    /// standard with errorList
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V22");

            switch (exception)
            {
                case JsonSerializationException _:
                    await GenerateJsonSerializationException(response, logger, exception, requestManager);
                    break;
                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.ContentType = "application/json;charset=utf-8";

                    if (_mediatorException.Data.Contains("DuplicateTrxResponse"))
                    {
                        var resBodyString = _mediatorException.Data["DuplicateTrxResponse"].ToSafeString();
                        var jObject = resBodyString.JsonDeserialize<JObject>();
                        jObject["RsCode"] = _mediatorException.RsCode;
                        jObject["Message"] = "تراکنش قبلا انجام شده و موفقيت آميز بوده است";
                        response.Body = jObject.ToJson();
                        response.HttpStatusCode = HttpStatusCode.OK;
                    }
                    else
                    {
                        response.HttpStatusCode = HttpStatusCode.BadRequest;
                        resultMessage = await requestManager.GetResultMessageByRsCode(_mediatorException.RsCode);
                        response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, requestManager, logger, _mediatorException.FraudRsCode, _mediatorException.FraudMessage, _mediatorException.ErrorList);
                    }
                    break;
                case SepahGateException _:
                    GenerateSepahGateException(response, exception);
                    break;
                case ASManagerGateException _:
                    GenerateAsManagerException(response, exception);
                    break;
                case ServiceBusClientException ex:
                    logger?.LogWarning(exception.Message, ex);
                    response.HttpStatusCode = ex.HttpStatusCode;
                    var uMessageName = ex.ExceptionMessage.UserMessageName;
                    resultMessage = await requestManager.GetResultMessageByTitle(uMessageName);
                    response.ContentType = "application/json;charset=utf-8";
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, requestManager, logger);
                    break;
                case FinxException finxException:
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        logger?.LogWarning(exception.Message, finxException);
                    else
                        logger?.LogError(exception.Message, finxException);
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    var userMessageName = finxException.ExceptionMessage.UserMessageName;
                    resultMessage = await requestManager.GetResultMessageByTitle(userMessageName);
                    response.ContentType = "application/json;charset=utf-8";
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, requestManager, logger);
                    break;
                //case DbEntityValidationException dbEntityValidationException:
                //    var validationErrors = dbEntityValidationException.EntityValidationErrors;
                //    StringBuilder errorMessage = new StringBuilder();
                //    if (validationErrors != null && validationErrors.Any())
                //    {
                //        foreach (DbEntityValidationResult dbEntityValidationResult in validationErrors)
                //            errorMessage.Append($"field {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.PropertyName} raised error {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.ErrorMessage}");

                //        var systemMessage = await requestManager.GetResultMessageByRsCode(1038);
                //        var message = new Message
                //        {
                //            RsCode = 1038,
                //            FaMessage = systemMessage.FaMessage,
                //            EnMessage = systemMessage.EnMessage,
                //            Title = "DbEntityValidationException"
                //        };

                //        logger?.LogWarning(errorMessage.ToString());
                //        response.HttpStatusCode = HttpStatusCode.BadRequest;
                //        response.ContentType = "application/json;charset=utf-8";
                //        response.Body = await GenerateLogMessage(message, response.HttpStatusCode,requestManager);
                //    }
                //    break;
                case HttpRequestException _:
                    response.ContentType = "application/json;charset=utf-8";
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    response.Body = FinxResult("خطا در برقراری ارتباط با سرویس", "null", "API_503", (int)HttpStatusCode.ServiceUnavailable, logger);
                    break;
                default:
                    response.ContentType = "application/json;charset=utf-8";
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    logger.LogError(exception, exception.Message);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, requestManager, logger);
                    break;
            }
        }
        private async Task<string> GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode, IRequestManager requestManager, ILogger logger, string fraudRsCode = null, string fraudMessage = null, List<ErrorItem> errorList = null)
        {
            var rsCode = resultMessage?.RsCode ?? 0;
            var message = resultMessage?.FaMessage ?? "";

            if (errorList == null || !errorList.Any())
                return GenerateJsonResponseMessage(rsCode, message, fraudRsCode, fraudMessage);

            foreach (var error in errorList)
                error.Desc = string.IsNullOrWhiteSpace(error.Desc)
                    ? (await requestManager.GetResultMessageByRsCode(error.Code)).FaMessage
                    : error.Desc;

            var res = GenerateJsonResponseMessage(rsCode, message, fraudRsCode, fraudMessage, errorList);

            logger?.LogWarning($"Res: {res}, StatusCode: {statusCode}");
            return res;
        }

        private string GenerateJsonResponseMessage(int rsCode, string message, string fraudRsCode = null, string fraudMessage = null, List<ErrorItem> errorList = null)
        {
            var response = new Dictionary<string, object>
                    {
                        { "RsCode", rsCode },
                        { "Message", message },
                        { "IsSuccess", false }
                    };

            if (!string.IsNullOrEmpty(fraudRsCode))
                response.Add("FraudRsCode", fraudRsCode);

            if (!string.IsNullOrEmpty(fraudMessage))
                response.Add("FraudMessage", fraudMessage);

            if (errorList != null)
                response.Add("ErrorList", errorList.Select(a => new
                {
                    a.Code,
                    a.Desc,
                    a.ParamName,
                    a.ParamPath
                }));

            return response.ToJson();
        }

        protected async Task GenerateJsonSerializationException(ExceptionHandlerResponse response, ILogger logger, Exception exception, IRequestManager requestManager)
        {
            response.HttpStatusCode = HttpStatusCode.BadRequest;

            var systemMessage = await requestManager.GetResultMessageByRsCode(1038);
            var message = new Message
            {
                RsCode = 1038,
                FaMessage = systemMessage.FaMessage,
                EnMessage = systemMessage.EnMessage,
                Title = "JsonSerializationError"
            };
            response.ContentType = "application/json;charset=utf-8";
            response.Body = await GenerateLogMessage(message, response.HttpStatusCode, requestManager, logger);
        }

        private string FinxResult(string message, string data, string messageCode, int statusCode, ILogger logger)
        {
            if (statusCode == (int)HttpStatusCode.Unauthorized)
                logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", statusCode, message, messageCode);
            else
                logger?.LogInformation("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", statusCode, message, messageCode);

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