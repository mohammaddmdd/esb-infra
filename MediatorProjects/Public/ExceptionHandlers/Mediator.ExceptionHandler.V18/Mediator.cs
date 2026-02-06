using System;
using System.Net;
using System.Linq;
using Newtonsoft.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.ExceptionHandler.V18.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using Mediator.ExceptionHandler.V18.Models.SubModels;

//ESBEX-2840
namespace Mediator.ExceptionHandler.V18
{
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            logger.LogInformation("Try to handle Exception V18");

            switch (exception)
            {
                case JsonSerializationException _:
                    response.HttpStatusCode = HttpStatusCode.BadRequest;
                    response.ContentType = "application/json";
                    response.Body = await GenerateLogMessage(await requestManager.GetResultMessageByRsCode(1038), logger, response.HttpStatusCode);
                    break;

                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, _mediatorException.Message);
                    response.ContentType = "application/json";
                    response.Body = await GenerateLogMessage(await requestManager.GetResultMessageByRsCode(_mediatorException.RsCode), requestResponse, logger, response, _mediatorException);
                    if (_mediatorException.Message.ToLower().Contains("jsonserializationexception") || _mediatorException.RsCode == 1038)
                        response.HttpStatusCode = HttpStatusCode.BadRequest;
                    break;
                default:
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;
                    logger.LogError(exception, exception.Message);
                    response.Body = await GenerateLogMessage(await requestManager.GetResultMessageByRsCode(0), logger, response.HttpStatusCode);
                    break;
            }
            response.ContentType = "application/json";

        }
        private async Task<string> GenerateLogMessage(Message resultMessage, ILogger logger, HttpStatusCode statusCode)
        {
            var result = Result.Create(resultMessage).ToSafeJson();
            logger?.LogWarning($"Res: {result}, StatusCode: {statusCode}");
            return result;
        }
        private async Task<string> GenerateLogMessage(Message resultMessage, RequestResponseModel requestResponse, ILogger logger, ExceptionHandlerResponse response, MediatorException _mediatorException)
        {
            string result;
            var existPure = requestResponse.RequestHeaders.TryGetValue("IsPure", out var isPure);
            if (requestResponse.RequestUrl.ToLower().Contains("estelamchequedetails"))
            {
                if (_mediatorException.ErrorList != null && _mediatorException.ErrorList.Any())
                {
                    if (_mediatorException.Data != null && _mediatorException.Data.Contains("AddEndpoint"))
                    {
                        response.HttpStatusCode = HttpStatusCode.OK;
                        if (existPure && isPure[0].ToSafeBool())
                        {
                            var error = _mediatorException.ErrorList.FirstOrDefault();
                            result = EstelamChequeDetailsEndPointResult.Create(error.Desc, error.Code).ToSafeJson();

                        }
                        else
                        {
                            if (_mediatorException.ErrorList.FirstOrDefault().Code == 1038)
                                result = SamatEstelamChequeDetailsResult.Create(resultMessage, _mediatorException.ErrorList.FirstOrDefault()).ToSafeJson();
                            else
                                result = SamatEstelamChequeDetailsResult.Create(resultMessage, _mediatorException.ErrorList.FirstOrDefault()).ToSafeJson();

                        }
                    }
                    else
                    {
                        response.HttpStatusCode = HttpStatusCode.InternalServerError;
                        if (existPure && isPure[0].ToSafeBool())
                        {
                            if (_mediatorException.ErrorList.FirstOrDefault().Code == 1038)
                                result = EstelamChequeDetailsEndPointResult.Create().ToSafeJson();
                            else
                            {
                                var error = _mediatorException.ErrorList.FirstOrDefault();
                                result = EstelamChequeDetailsEndPointResult.Create(error.Desc, error.Code).ToSafeJson();
                            }
                        }
                        else
                        {
                            if (_mediatorException.ErrorList.FirstOrDefault().Code == 1038)
                                result = SamatEstelamChequeDetailsResult.CreateWithNull(resultMessage, _mediatorException.ErrorList.FirstOrDefault()).ToSafeJson();
                            else
                                result = SamatEstelamChequeDetailsResult.Create(resultMessage, _mediatorException.ErrorList.FirstOrDefault()).ToSafeJson();

                        }
                    }
                }
                else
                {
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;

                    if (existPure && isPure[0].ToSafeBool())
                    {
                        var error = _mediatorException.ErrorList.FirstOrDefault();
                        result = EstelamChequeDetailsEndPointResult.Create(resultMessage.FaMessage, resultMessage.RsCode).ToSafeJson();
                    }
                    else
                        result = Result.Create(resultMessage).ToSafeJson();
                }

                logger?.LogWarning($"Res: {result}, StatusCode: {resultMessage.RsCode}");
                return result;
            }
            else
            {
                if (_mediatorException.ErrorList != null && _mediatorException.ErrorList.Any() && _mediatorException.Data != null && _mediatorException.Data.Contains("AddEndpoint"))
                {
                    response.HttpStatusCode = HttpStatusCode.OK;
                    if (existPure && isPure[0].ToSafeBool())
                    {
                        var error = _mediatorException.ErrorList.FirstOrDefault();
                        result = EstelamChequeEndPointResult.Create(error.Desc, error.Code).ToSafeJson();
                    }
                    else
                        result = SamatEstelamChequeResult.Create(resultMessage, _mediatorException.ErrorList.FirstOrDefault()).ToSafeJson();
                }
                else
                {
                    response.HttpStatusCode = HttpStatusCode.InternalServerError;

                    if (existPure && isPure[0].ToSafeBool())
                        result = EstelamChequeEndPointResult.Create(resultMessage.FaMessage, resultMessage.RsCode).ToSafeJson();
                    else
                        result = Result.Create(resultMessage).ToSafeJson();
                }

                logger?.LogWarning($"Res: {result}, StatusCode: {resultMessage.RsCode}");
                return result;
            }
        }
    }
}
