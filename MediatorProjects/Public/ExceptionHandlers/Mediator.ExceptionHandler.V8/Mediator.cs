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
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json.Linq;

namespace Mediator.ExceptionHandler.V8
{
    /// <summary>
    /// standard with errorList's values
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V8");
            switch (exception)
            {
                case JsonSerializationException _:
                    await GenerateJsonSerializationException(response, logger, exception, requestManager);
                    break;
                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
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
                        response.ContentType = "application/json";
                        response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager, _mediatorException.ErrorList);
                    }
                    break;
                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = ex.HttpStatusCode;
                    var uMessageName = ex.ExceptionMessage.UserMessageName;
                    resultMessage = await requestManager.GetResultMessageByTitle(uMessageName);
                    response.ContentType = "application/json";
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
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
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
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
                //        response.ContentType = "application/json";
                //        response.Body = await GenerateLogMessage(message, response.HttpStatusCode);
                //    }
                //    break;
                case HttpRequestException _:
                    response.ContentType = "application/json";
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    response.Body = FinxResult("خطا در برقراری ارتباط با سرویس", "null", "API_503", (int)HttpStatusCode.ServiceUnavailable, logger);
                    break;
                default:
                    response.ContentType = "application/json";
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    logger.LogError(exception, exception.Message);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;
            }
        }
        private async Task<string> GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode, ILogger logger, IRequestManager requestManager, List<ErrorItem> errorList = null)
        {

            var rsCode = resultMessage?.RsCode ?? 0;
            var message = resultMessage?.FaMessage ?? "";


            if (errorList == null)
                return new
                {
                    RsCode = rsCode,
                    Message = message,
                    IsSuccess = false
                }.ToJson();

            foreach (var error in errorList)
                error.Desc = string.IsNullOrWhiteSpace(error.Desc) ? (await requestManager.GetResultMessageByRsCode(error.Code)).FaMessage : error.Desc;

            var res = new
            {
                RsCode = rsCode,
                Message = message,
                IsSuccess = false,
                ErrorList = errorList.Select(a =>
                {
                    if (a is ErrorItemWithValue eWithValue)
                        return new ErrorItemWithValue
                        {
                            Code = eWithValue.Code,
                            Desc = eWithValue.Desc,
                            ParamName = eWithValue.ParamName,
                            ParamPath = eWithValue.ParamPath,
                            Values = eWithValue.Values
                        };

                    return new ErrorItemWithValue
                    {
                        Code = a.Code,
                        Desc = a.Desc,
                        ParamName = a.ParamName,
                        ParamPath = a.ParamPath,
                        Values = null
                    };

                })
            }.ToJson();

            logger?.LogWarning($"Res: {res}, StatusCode: {statusCode}");
            return res;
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
            response.ContentType = "application/json";
            response.Body = await GenerateLogMessage(message, response.HttpStatusCode, logger, requestManager);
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
