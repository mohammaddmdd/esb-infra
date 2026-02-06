using System;
using System.Net;
using System.Linq;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.ExceptionHandler.V9.Models;
using Mediator.ExceptionHandler.V9.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;

namespace Mediator.ExceptionHandler.V9
{
    /// <summary>
    /// GetBankCertInfo
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            Message resultMessage;
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V9");
            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.ContentType = AcceptV9Const.ContentTypeJson;
                    resultMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.ContentType = AcceptV9Const.ContentTypeJson;
                    resultMessage = await requestManager.GetResultMessageByRsCode(_mediatorException.RsCode);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager, _mediatorException.ErrorList);
                    break;

                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = ex.HttpStatusCode;
                    response.ContentType = AcceptV9Const.ContentTypeJson;
                    resultMessage = await requestManager.GetResultMessageByTitle(ex.ExceptionMessage.UserMessageName);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case FinxException finxException:
                    if (finxException.HttpStatusCode == HttpStatusCode.Unauthorized)
                        logger?.LogWarning(finxException, exception.Message);
                    else
                        logger?.LogError(finxException, exception.Message);
                    response.HttpStatusCode = finxException.HttpStatusCode;
                    response.ContentType = AcceptV9Const.ContentTypeJson;
                    resultMessage = await requestManager.GetResultMessageByTitle(finxException.ExceptionMessage.UserMessageName);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                case HttpRequestException _:
                    response.ContentType = AcceptV9Const.ContentTypeJson;
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.ServiceUnavailable;
                    resultMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;

                default:
                    response.ContentType = AcceptV9Const.ContentTypeJson;
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    logger.LogError(exception, exception.Message);
                    resultMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.UnknownError);
                    response.Body = await GenerateLogMessage(resultMessage, response.HttpStatusCode, logger, requestManager);
                    break;
            }
        }

        private async Task<string> GenerateLogMessage(Message resultMessage, HttpStatusCode statusCode, ILogger logger, IRequestManager requestManager, List<ErrorItem> errorList = null)
        {
            if (errorList == null)
                return new Result
                {
                    certID = null,
                    accessno = null,
                    bankID = null,
                    bankName = null,
                    branchCode = null,
                    branchName = null,
                    amount = null,
                    persianDate = null,
                    company = null,
                    account = null,
                    shebaID = null,
                    message = resultMessage.FaMessage,
                    respCode = (int)RespCodeType.Exception,
                }.ToJson();

            var error = errorList.FirstOrDefault();
            error.Desc = !string.IsNullOrEmpty(error.Desc)
                ? error.Desc
                : await GetDescriptionMessage(error.Code, requestManager);

            var res = new Result
            {
                certID = null,
                accessno = null,
                bankID = null,
                bankName = null,
                branchCode = null,
                branchName = null,
                amount = null,
                persianDate = null,
                company = null,
                account = null,
                shebaID = null,
                message = !new[] { 1, 2, 3, 4 }.Contains(error.Code) ? resultMessage.FaMessage : error.Desc,
                respCode = !new[] { 1, 2, 3, 4 }.Contains(error.Code) ? (int)RespCodeType.Exception : error.Code,
            }.ToJson();

            logger?.LogWarning($"Res: {res}, StatusCode: {statusCode}");
            return res;
        }

        private async Task<string> GetDescriptionMessage(int code, IRequestManager requestManager)
        {
            Message message;
            message = code switch
            {
                (int)RespCodeType.NotExist => (await requestManager.GetResultMessageByRsCode((int)RsCodeType.NotFoundPaymentCertificatewithThisCertificateCode)),
                (int)RespCodeType.InvalidCertID => (await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidCertificateCode)),
                (int)RespCodeType.InvalidCredential => (await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongUsernameOrPassword)),
                _ => (await requestManager.GetResultMessageByRsCode(code)),
            };
            return message.FaMessage;
        }
    }
}
