using System;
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
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json.Linq;

namespace Mediator.ExceptionHandler.V6
{

    /// <summary>
    /// Shaparak
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V6");

            switch (exception)
            {
                case JsonSerializationException _:
                    await GenerateJsonSerializationException(response, logger, exception, requestManager);
                    break;
                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    resultMessage = await requestManager.GetResultMessageByRsCode(_mediatorException.RsCode);
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(resultMessage, response.HttpStatusCode, logger);

                    var dataObject = (JObject)JsonConvert.DeserializeObject(_mediatorException.Data.ToJson());
                    dataObject.TryGetValue("extraData", out var extraData);
                    response.Body = GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, _mediatorException.Message, extraData.ToSafeString());
                    break;
                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = ex.HttpStatusCode;
                    var uMessageName = ex.ExceptionMessage.UserMessageName;
                    resultMessage = await requestManager.GetResultMessageByTitle(uMessageName);
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(resultMessage, response.HttpStatusCode, logger);
                    break;
                case FinxException finxException:
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        logger?.LogWarning(finxException, exception.Message);
                    else
                        logger?.LogError(finxException, exception.Message);
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    var userMessageName = finxException.ExceptionMessage.UserMessageName;
                    resultMessage = await requestManager.GetResultMessageByTitle(userMessageName);
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(resultMessage, response.HttpStatusCode, logger);
                    break;
                //case DbEntityValidationException dbEntityValidationException:
                //    var validationErrors = dbEntityValidationException.EntityValidationErrors;
                //    StringBuilder errorMessage = new StringBuilder();
                //    if (validationErrors != null && validationErrors.Any())
                //    {
                //        foreach (DbEntityValidationResult dbEntityValidationResult in validationErrors)
                //        {
                //            errorMessage.Append($"field {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.PropertyName} raised error {dbEntityValidationResult.ValidationErrors.FirstOrDefault()?.ErrorMessage}");
                //        }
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
                //        response.ContentType = "application/json";
                //        response.Body = GenerateLogMessage(message, response.HttpStatusCode);
                //    }
                //    break;
                case HttpRequestException _:
                    response.ContentType = "application/json";
                    logger?.LogWarning(exception, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    response.Body = FinxResult("خطا در برقراری ارتباط با سرویس", "null", "API_503", (int)HttpStatusCode.ServiceUnavailable, logger);
                    break;
                case AuthenticationException s:
                    response.ContentType = "application/json";
                    response.HttpStatusCode = HttpStatusCode.Unauthorized;
                    resultMessage = await requestManager.GetResultMessageByRsCode(815);
                    logger.LogWarning(exception, exception.Message);
                    response.Headers["WWW-Authenticate"] = "Basic realm=\"UNAUTHORIZED\"";
                    response.Body = GenerateLogMessage(resultMessage, response.HttpStatusCode, logger);
                    break;
                default:
                    response.ContentType = "application/json";
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    logger.LogError(exception, exception.Message);
                    response.Body = GenerateLogMessage(resultMessage, response.HttpStatusCode, logger);
                    break;
            }
        }
        private string GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode, ILogger logger, string mediatorMessage = null, string extraData = null)
        {
            var message = string.IsNullOrWhiteSpace(mediatorMessage) ? resultMessage?.EnMessage ?? string.Empty : mediatorMessage;
            var errorList = new List<object>
            {
                new
                {
                    errorCode = resultMessage.RsCode,
                    errorDescription = message,
                    extraData = !string.IsNullOrWhiteSpace(extraData) ? extraData : string.Empty
                }
            };
            //var errorList = new List<object>
            //{
            //    new
            //    {
            //        errorCode = 11,
            //        errorDescription = message,
            //        extraData = ""
            //    }
            //};

            var res = new
            {
                errors = errorList
            }.ToJson();

            logger?.LogWarning($"Res: {res}, StatusCode: {statusCode}");
            return res;
        }
        protected async Task GenerateJsonSerializationException(ExceptionHandlerResponse response, ILogger logger, Exception exception, IRequestManager requestManager)
        {
            response.HttpStatusCode = HttpStatusCode.BadRequest;
            var data = exception.Data["JsonSerializationRequiredError"] as List<string>;
            if (data != null && data.Any())
            {
                string errorMessage = $@"مقادیر ورودی ({string.Join(",", data)}) نامعتبر هستند.";
                //    logger?.Info("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}",
                //statusCode, message, rsCode);
                logger.LogWarning(errorMessage);
            }

            var systemMessage = await requestManager.GetResultMessageByRsCode(1038);
            var message = new Message
            {
                RsCode = 1038,
                FaMessage = systemMessage.FaMessage,
                EnMessage = systemMessage.EnMessage,
                Title = "JsonSerializationError"
            };
            response.ContentType = "application/json";
            response.Body = GenerateLogMessage(message, response.HttpStatusCode, logger);
        }
        private string FinxResult(string message, string data, string messageCode, int statusCode, ILogger logger)
        {
            if (statusCode == (int)HttpStatusCode.Unauthorized)
                logger?.LogWarning("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", statusCode, message, messageCode);
            else
                logger?.LogInformation("Response = StatusCode : {ResponseStatusCode} , Message : {ErrorResponseMessage} , MessageCode : {ErrorResponseMessageCode}", statusCode, message, messageCode);

            return $"{{{Environment.NewLine}\"message\": \"{message}\",{Environment.NewLine}\"data\": {data},{Environment.NewLine}\"messageCode\": \"{messageCode}\"{Environment.NewLine}}}";
        }
    }
}
