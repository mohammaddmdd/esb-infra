using System;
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
using System.Collections.Generic;
using System.Linq;
using Mediator.ExceptionHandler.V3.Models;
using ResultData = Mediator.ExceptionHandler.V3.Models.ResultData;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.ExceptionHandler.V3
{
    /// <summary>
    /// Harim-Shetab
    /// </summary>
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            response.Headers[ServiceBus.ApiGateway.Core.Business.Constants.Header.ResponseSchema] = ServiceBus.ApiGateway.Core.Business.Constants.ResponseSchema.ESB;
            logger.LogInformation("Try to handle Exception V3");
            switch (exception)
            {
                case JsonSerializationException _:
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(response.HttpStatusCode, logger, generalExc: true);
                    break;
                case MediatorException _mediatorException:
                    logger?.LogWarning(_mediatorException, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(response.HttpStatusCode, logger, _mediatorException);
                    break;
                case ServiceBusClientException ex:
                    logger?.LogWarning(ex, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(response.HttpStatusCode, logger, generalExc: true);
                    break;
                case FinxException finxException:
                    logger?.LogWarning(finxException, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(response.HttpStatusCode, logger, generalExc: true);
                    break;
                case HttpRequestException _:
                    logger?.LogWarning(exception.Message, exception);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(response.HttpStatusCode, logger, generalExc: true);
                    break;
                default:
                    logger.LogError(exception, exception.Message);
                    response.HttpStatusCode = HttpStatusCode.OK;
                    response.ContentType = "application/json";
                    response.Body = GenerateLogMessage(response.HttpStatusCode, logger, generalExc: true);
                    break;
            }
        }
        private string GenerateLogMessage(HttpStatusCode statusCode, ILogger logger, MediatorException mediatorException = null, bool generalExc = false)
        {
            string res;
            if (generalExc)
            {
                res = new FailedResult()
                {
                    Status = 401,
                    Description = "Invalid credential",
                    Result = new List<ResultData>
                    {
                        new ResultData
                        {
                            Code = "INVALID_CREDENTIAL",
                            Param = "",
                            Values = new List<object>(),
                            Description = "Invalid credential"
                        }
                    }
                }.ToJson();
            }
            else
            {
                if (mediatorException.ErrorList == null || !mediatorException.ErrorList.Any())
                {
                    res = new FailedResult()
                    {
                        Status = mediatorException.RsCode,
                        Description = mediatorException.Message,
                        Result = new List<ResultData>()
                    }.ToJson();
                }
                else
                    res = new FailedResult()
                    {
                        Status = mediatorException.RsCode,
                        Description = mediatorException.Message,
                        Result = mediatorException.ErrorList.Select(a =>
                        {
                            var eWithValue = a as ErrorItemWithValue;
                            return new ResultData
                            {
                                Code =eWithValue.Code.ToString(),
                                Description = eWithValue.Desc,
                                Param = eWithValue.ParamName,
                                Values = new List<object>()
                            };
                        }).ToList()

                    }.ToJson();
            }

            logger?.LogWarning($"Res: {res}, StatusCode: {statusCode}");
            return res;
        }
    }
}
