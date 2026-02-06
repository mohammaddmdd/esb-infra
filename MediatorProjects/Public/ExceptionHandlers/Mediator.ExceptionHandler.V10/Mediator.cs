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
using Mediator.ExceptionHandler.V10.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using Mediator.ExceptionHandler.V10.Helpers;
using System.Text;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.TokenCryptography;
using System.Security.Cryptography.X509Certificates;

namespace Mediator.ExceptionHandler.V10
{
    /// <summary>
    /// AhkamSOAPException
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger, IBackendCacheService cacheService)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V10");
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.ContentType = "text/xml; charset=utf-8";
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager, cacheService);
                    break;

                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.ContentType = "text/xml; charset=utf-8";
                    response.Body = await GenerateLogMessage(_mediatorException.RsCode, _mediatorException.Message, response.HttpStatusCode, logger, requestManager, cacheService);
                    break;

                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = ex.HttpStatusCode;
                    response.ContentType = "text/xml; charset=utf-8";
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager, cacheService);
                    break;

                case FinxException finxException:
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        logger?.LogWarning(finxException, exception.Message);
                    else
                        logger?.LogError(finxException, exception.Message);
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    response.ContentType = "text/xml; charset=utf-8";
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager, cacheService);
                    break;

                case HttpRequestException _:
                    response.ContentType = "text/xml; charset=utf-8";
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager, cacheService);
                    break;

                default:
                    response.ContentType = "text/xml; charset=utf-8";
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    logger.LogError(exception, exception.Message);
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    response.Body = await GenerateLogMessage(resultMessage.RsCode, resultMessage.FaMessage, response.HttpStatusCode, logger, requestManager, cacheService);
                    break;
            }
        }

        public Task MediateResponse(Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            throw new NotImplementedException();
        }

        public Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            throw new NotImplementedException();
        }

        private async Task<string> GenerateLogMessage(int rsCode, string message, HttpStatusCode statusCode, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var useEncryption = SystemSettings.RequestManagerOptions.MediatorOptions["Ex-InitOrder-SiaghUseEncryption"].ToSafeBool();
            if (message.Contains("exception", StringComparison.OrdinalIgnoreCase))
            {
                var unknownMessage = await requestManager.GetResultMessageByRsCode(0);
                message = unknownMessage.FaMessage;
            }

            var validRscodeRange = SystemSettings.RequestManagerOptions.MediatorOptions["ValidAhkamRsCodeRange"].Split(":");
            if (rsCode < validRscodeRange.FirstOrDefault().ToSafeInt() || rsCode > validRscodeRange.LastOrDefault().ToSafeInt())
                rsCode = 0;

            var result = AhkamError.Set(rsCode, message).ToJson();

            if (useEncryption)
            {
                //var certificate = await CommonHelper.LoadCertificate(SystemSettings.RequestManagerOptions.MediatorOptions["Ex-CalculateResult-SiaghCertificateThumbprint"].ToSafeString(), "Siagh", cacheService, logger);
                var certificate = CommonHelper.GetCertificate(logger);
                if (!string.IsNullOrWhiteSpace(certificate.result))
                {
                    result = certificate.result;
                }
                else
                {
                    var privateKey = SystemSettings.RequestManagerOptions.MediatorOptions["Ex-CalculateResult-SiaghRsaPrivateKey"];

                    var aesKey = Convert.FromBase64String(SystemSettings.RequestManagerOptions.MediatorOptions["Ex-InitOrder-SiaghAESKey"]);

                    var iv = Enumerable.Repeat<byte>(0x0, 16).ToArray();

                    var encResult = CommonHelper.CreateEncryptedData(result.ConvertToBytes(), certificate.cert, privateKey, aesKey, iv, logger);

                    result = encResult;
                }
            }

            var res = $@"<SignedOutput>{result}</SignedOutput>";

            logger?.LogWarning($"Res: {res}, StatusCode: {statusCode}");

            return res;
        }        
    }
}