using System;
using System.Net;
using System.Linq;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using Mediator.ExceptionHandler.V11.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json.Linq;
using Mediator.ExceptionHandler.V11.Helpers;

namespace Mediator.ExceptionHandler.V11
{
    /// <summary>
    /// AhkamJsonException
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V11");
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(requestResponse,resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException,$"Code:{_mediatorException.RsCode} -- msg:{_mediatorException.Message}" );
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.ContentType = "application/json";
                    response.Body = await GenerateLogMessage(requestResponse, _mediatorException.RsCode, _mediatorException.Message, response.HttpStatusCode, logger, requestManager, _mediatorException.ErrorList);
                    break;

                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = ex.HttpStatusCode;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(requestResponse, resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case FinxException finxException:
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        logger?.LogWarning(finxException, exception.Message);
                    else
                        logger?.LogError(finxException, exception.Message);
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    response.ContentType = "application/json";
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(requestResponse, resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case HttpRequestException _:
                    response.ContentType = "application/json";
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(requestResponse, resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                default:
                    response.ContentType = "application/json";
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    logger.LogError(exception, exception.Message);
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(requestResponse, resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager);
                    break;
            }
        }

        private async Task<string> GenerateLogMessage(RequestResponseModel requestResponse,int rsCode, string message, HttpStatusCode statusCode, ILogger logger, IRequestManager requestManager, List<ErrorItem> errorList = null)
        {
            if (message.Contains("exception", StringComparison.OrdinalIgnoreCase))
            {
                logger?.LogWarning($"exception message:{message}");
                var unknownMessage = await requestManager.GetResultMessageByRsCode(0);
                message = unknownMessage.FaMessage;                
            }

            var validRscodeRange = SystemSettings.RequestManagerOptions.MediatorOptions["ValidAhkamRsCodeRange"].Split(":");
            if (rsCode < validRscodeRange.FirstOrDefault().ToSafeInt() || rsCode > validRscodeRange.LastOrDefault().ToSafeInt())
                rsCode = 0;
           
            var body = requestResponse.RequestBodyBytes.ConvertToString();
            var input = JObject.Parse(body);
            var encryptedKey = CommonHelper.ExtractData(input, "encryptedKey");
            var encryptedSignedMessage = CommonHelper.ExtractData(input, "encryptedSignedMessage");
            var response = AhkamError.Set(rsCode, message).ToJson();
            var isEnc = !string.IsNullOrWhiteSpace(encryptedKey) && !string.IsNullOrWhiteSpace(encryptedSignedMessage);            

            if (isEnc)
            { 
                response = CreateEncMsg(response,
                    requestResponse.Module.RequestModuleApi.ModuleApiAppSettings.FirstOrDefault(f => f.Key == "Ex-Siagh-PrivateKey").Value,
                    requestResponse.Module.RequestModuleApi.ModuleApiAppSettings.FirstOrDefault(f => f.Key == "Ex-Siagh-PublicKey").Value,
                    logger);                 
            }

            logger?.LogWarning($"Res: {response} StatusCode: {statusCode} RsCode:{rsCode} IsEnc:{isEnc}");

            return response;
        }

        private string CreateEncMsg(string body, string privateKey, string publicKey, ILogger logger)
        {
            var signMessage = CommonHelper.SignMessage(body, privateKey, logger);
            if (signMessage == null)
                throw new MediatorException("ProblemInSignData", 0);

            var encMessage = CommonHelper.EncryptMessage(signMessage, publicKey, logger);
            if (encMessage == null)
                throw new MediatorException("ProblemInEncData", 0);

            return encMessage.ToSafeJson();
        }
    }
}