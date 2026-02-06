using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.ExceptionHandler.V15.Models;
using System.Linq;

namespace Mediator.ExceptionHandler.V15
{
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, System.Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V15");

            var providerCode = requestResponse?.Module?.RequestModuleApi?.ModuleApiAppSettings?.FirstOrDefault(f => f.Key == "Ex-SitaadShahkar-ProviderCode").Value;
            var rsCode = "520";
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("SitaadShahkar", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, providerCode, response.HttpStatusCode, logger);
                    break;
                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("SitaadShahkar", "400");
                    response.Body = GenerateLogMessage(resultMessage, "400", providerCode, response.HttpStatusCode, logger);
                    break;
                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetThirdPartyResultMessages("SitaadShahkar", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, providerCode, response.HttpStatusCode, logger);
                    break;
                case HttpRequestException _:
                    response.ContentType = "application/json";
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    resultMessage = await requestManager.GetThirdPartyResultMessages("SitaadShahkar", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, providerCode, response.HttpStatusCode, logger);
                    break;
                default:
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    logger.LogError(exception, exception.Message);
                    resultMessage = await requestManager.GetThirdPartyResultMessages("SitaadShahkar", rsCode);
                    response.Body = GenerateLogMessage(resultMessage, rsCode, providerCode, response.HttpStatusCode, logger);
                    break;
            }

        }
        private string GenerateLogMessage(Message resultMessage, string rsCode, string providerCode, HttpStatusCode statusCode, ILogger logger)
        {
            var result = Result.CreateUnSuccess(resultMessage, rsCode.ToSafeLong(), providerCode).ToSafeJson();
            logger?.LogWarning($"Res: {result}, StatusCode: {statusCode}");
            return result;
        }
    }
}