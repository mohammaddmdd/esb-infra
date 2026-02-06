using System;
using System.Net;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.ExceptionHandler.V13.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;

namespace Mediator.ExceptionHandler.V13
{
    /// <summary>
    /// TaxPayerException
    /// </summary>
    
    // ESBEX-2389
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            var rscode = 1000;
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V13");
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", $"{rscode}");
                    response.Body = GenerateLogMessage(rscode, resultMessage.FaMessage, response.HttpStatusCode, logger);
                    break;

                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";

                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", $"{_mediatorException.RsCode}");
                    response.Body = GenerateLogMessage(_mediatorException.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger);
                    break;

                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", $"{rscode}");
                    response.Body = GenerateLogMessage(rscode, resultMessage.FaMessage, response.HttpStatusCode, logger);
                    break;

                case FinxException finxException:
                  
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                    {
                        logger?.LogWarning(finxException, exception.Message);
                        rscode = 1002;
                    }
                    else if (finxException.HttpStatusCode == HttpStatusCode.ServiceUnavailable)
                    {
                        logger?.LogWarning(finxException, exception.Message);
                        rscode = 1001;
                    }
                    else
                        logger?.LogError(finxException, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", $"{rscode}");
                    response.Body = GenerateLogMessage(rscode, resultMessage.FaMessage, response.HttpStatusCode, logger);
                    break;

                case HttpRequestException _:
                    response.ContentType = "application/json";
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", $"{rscode}");
                    response.Body = GenerateLogMessage(rscode, resultMessage.FaMessage, response.HttpStatusCode, logger);
                    break;

                default:
                    response.ContentType = "application/json";
                    response.HttpStatusCode = HttpStatusCode.OK;
                    logger.LogError(exception, exception.Message);
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", $"{rscode}");
                    response.Body = GenerateLogMessage(rscode, resultMessage.FaMessage, response.HttpStatusCode, logger);
                    break;
            }
        }


        private string GenerateLogMessage(int rsCode, string message, HttpStatusCode statusCode, ILogger logger)
        {
            var result = TaxPayerError.Set(rsCode, message).ToJson();
            logger?.LogWarning($"Res: {result}, StatusCode: {statusCode}");

            return result;
        }
    }
}