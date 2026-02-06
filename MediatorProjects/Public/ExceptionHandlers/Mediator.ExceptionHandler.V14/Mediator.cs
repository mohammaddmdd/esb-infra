using System.Net;
using System.Net.Http;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.Exception.Handler.V14.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;

//EX-2390
namespace Mediator.Exception.Handler.V14
{
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, System.Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V14");

            var rsCode = "1000";
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, response.HttpStatusCode, logger);
                    break;
                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", _mediatorException.RsCode.ToSafeString());
                    response.Body = GenerateLogMessage(resultMessage, _mediatorException.RsCode.ToString(), response.HttpStatusCode, logger);
                    break;
                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";

                    if (ex.HttpStatusCode == HttpStatusCode.Unauthorized)
                        rsCode = "1002";
                    else if (ex.HttpStatusCode == HttpStatusCode.ServiceUnavailable)
                        rsCode = "1001";

                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", rsCode);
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
                    response.ContentType = "application/json";
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, response.HttpStatusCode, logger);
                    break;
                default:
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    logger.LogError(exception, exception.Message);
                    resultMessage = await requestManager.GetThirdPartyResultMessages("ExTaxPayer", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, response.HttpStatusCode, logger);
                    break;
            }

        }
        private string GenerateLogMessage(Message resultMessage, string rsCode, HttpStatusCode statusCode, ILogger logger)
        {
            var result = Result.Create(rsCode.ToSafeLong(), resultMessage.FaMessage).ToSafeJson();
            logger?.LogWarning($"Res: {result}, StatusCode: {statusCode}");
            return result;
        }
    }
}