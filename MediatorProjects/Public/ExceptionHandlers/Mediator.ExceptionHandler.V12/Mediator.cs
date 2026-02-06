using System;
using System.Net;
using System.Linq;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.ExceptionHandler.V12.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;

namespace Mediator.ExceptionHandler.V12
{
    /// <summary>
    /// BusinessAccount
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V12");
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", "300");
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    _mediatorException.RsCode = _mediatorException.RsCode == 0 ? 300 : _mediatorException.RsCode;
                    resultMessage = await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", _mediatorException.RsCode.ToSafeString());
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager, _mediatorException.RsCode, _mediatorException.ErrorList);
                    break;

                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", "300");
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case FinxException finxException:
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        logger?.LogWarning(finxException, exception.Message);
                    else
                        logger?.LogError(finxException, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", "300");
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case HttpRequestException _:
                    response.ContentType = "application/json";
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    resultMessage = await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", "300");
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                default:
                    response.ContentType = "application/json";
                    response.HttpStatusCode = HttpStatusCode.OK;
                    logger.LogError(exception, exception.Message);
                    resultMessage = await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", "300");
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;
            }
        }

        private async Task<string> GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode, ILogger logger, IRequestManager requestManager, int rsCode = 300, List<ErrorItem> errorList = null)
        {
            var result = new Result
            {
                ReturnValue = false,
                HasError = true,
                Errors = errorList != null ? (await Task.WhenAll(errorList.Select(async e => new Error()
                {
                    ErrorCd = e.Code.ToString(),
                    ErrorDsc = !string.IsNullOrWhiteSpace(e.ParamName) ? e.ParamName : (!string.IsNullOrWhiteSpace(e.Desc) ? e.Desc : (await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", e.Code.ToString())).FaMessage)
                }))).ToList() : new List<Error>() { new Error() { ErrorCd = rsCode.ToString(), ErrorDsc = resultMessage.FaMessage } }
            }.ToJson();

            logger?.LogWarning($"Res: {result}, StatusCode: {statusCode}");
            return result;
        }
    }
}
