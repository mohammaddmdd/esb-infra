using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.ExceptionHandler.V17.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;
using System.Linq;
using System.Globalization;

//ESBEX-2750
namespace Mediator.ExceptionHandler.V17
{
    public class Mediator : IExceptionMediator
    {
        public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
        {
            logger.LogInformation("Try to handle Exception V17");
            response.HttpStatusCode = HttpStatusCode.OK;
            response.ContentType = "application/json";
            var message = "به علت بروز مشکل عملیات شما انجام نشد";
            try
            {
                var requestBody = requestResponse.RequestBodyBytes.ConvertToString();
                var inputRequest = requestBody.JsonDeserialize<InputRequest>();
                switch (exception)
                {
                    case MediatorException _mediatorException:
                        var error = _mediatorException.ErrorList.FirstOrDefault();
                        logger?.LogWarning(_mediatorException, $"{_mediatorException.Message} RsCode:{_mediatorException.RsCode}");
                        var resultMessage = await requestManager.GetResultMessageByRsCode(error.Code);
                        message = string.IsNullOrWhiteSpace(error.ParamName) ? resultMessage.FaMessage : string.Format(resultMessage.FaMessage, error.ParamName);
                        break;
                    default:
                        logger.LogError(exception, exception.Message);
                        break;
                }
                response.Body = Result.Create(message, inputRequest).ToSafeJson();
            }
            catch (Exception ex)
            {
                response.Body = Result.Create(message).ToSafeJson();
                logger.LogError(ex, ex.Message);
            }
        }

    }
}