using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using System;
using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using Mediator.Exception.Handler.V19.Models;

//ESBEX-3085
namespace Mediator.Exception.Handler.V19
{
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, System.Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V19");

            response.HttpStatusCode = HttpStatusCode.OK;
            response.ContentType = "application/json";

            var rsCode = "1000";
            switch (exception)
            {
                case JsonSerializationException _:
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayerBalanceInfo", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, response.HttpStatusCode, logger);
                    break;
                
                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayerBalanceInfo", _mediatorException.RsCode.ToSafeString());
                    response.Body = GenerateLogMessage(resultMessage, _mediatorException.RsCode.ToString(), response.HttpStatusCode, logger);
                    break;
               
                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);

                    if (ex.HttpStatusCode == HttpStatusCode.Unauthorized)
                        rsCode = "1002";
                    else if (ex.HttpStatusCode == HttpStatusCode.ServiceUnavailable)
                        rsCode = "1001";

                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayerBalanceInfo", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, response.HttpStatusCode, logger);
                    break;

                case FinxException finxException:
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                    {
                        rsCode = "1002";
                        logger?.LogWarning(exception.Message, finxException);
                    }
                    else
                    {
                        if (finxException.HttpStatusCode == HttpStatusCode.ServiceUnavailable)
                            rsCode = "1001";
                        logger?.LogError(exception.Message, finxException);
                    }
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", rsCode);
                    response.ContentType = "application/json;charset=utf-8";
                    response.Body = GenerateLogMessage(resultMessage, rsCode, response.HttpStatusCode, logger);
                    break;
                
                case HttpRequestException _:
                    logger?.LogWarning(exception.Message, exception);
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, response.HttpStatusCode, logger);
                    break;
                
                default:
                    
                    logger.LogError(exception, exception.Message);
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, response.HttpStatusCode, logger);
                    break;
            }

        }
        private string GenerateLogMessage(Message resultMessage, string rsCode, HttpStatusCode statusCode, ILogger logger)
        {
            var result = Result.Create(rsCode.ToSafeInt(), resultMessage.FaMessage).ToSafeJson();
            logger?.LogWarning($"Res: {result}, StatusCode: {statusCode}");
            return result;
        }
    }
}