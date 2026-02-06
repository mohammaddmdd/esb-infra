using System.Net;
using Microsoft.Extensions.Logging;
using Mediator.ExceptionHandler.V21.Models;
using Mediator.ExceptionHandler.V21.Shared;
using Mediator.ExceptionHandler.V21.Helpers;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.ExceptionHandler.Models;

namespace Mediator.ExceptionHandler.V21;

public class Mediator : IExceptionMediator
{
    public const string GregorianDateTime = "GregorianDateTime";
    public const string SolarDateTime = "SolarDateTime";

    public async Task MediateResponse(RequestResponseModel requestResponse, Exception exception, ExceptionHandlerResponse response, IRequestManager requestManager, ILogger logger)
    {
        logger.LogInformation("Try to handle Exception V21");
        var rsCode = "400";
        response.HttpStatusCode = HttpStatusCode.BadRequest;
        response.ContentType = MediatorConst.ContentType;
        var resultMessage = await requestManager.GetResultMessageByRsCode(5263);
        switch (exception)
        {
            case MediatorException _mediatorException:
                var grTimeDiff = DateTime.Now;
                var grTimeDiffIndex = _mediatorException.Data.Keys.ToJson().JsonDeserialize<List<string>>().IndexOf("GregorianDateTime");
                if (grTimeDiffIndex != -1)
                {
                    var grtimeDiffStr = _mediatorException.Data.Values.ToJson().JsonDeserialize<List<string>>()[grTimeDiffIndex];
                    grTimeDiff = DateTime.Parse(grtimeDiffStr);
                }

                var solarTimeDiff = DateTime.Now;
                var solarTimeDiffIndex = _mediatorException.Data.Keys.ToJson().JsonDeserialize<List<string>>().IndexOf("SolarDateTime");
                if (solarTimeDiffIndex != -1)
                {
                    var solartimeDiffStr = _mediatorException.Data.Values.ToJson().JsonDeserialize<List<string>>()[solarTimeDiffIndex];
                    solarTimeDiff = DateTime.Parse(solartimeDiffStr);
                }

                var result = EsbResult.Create(rsCode.ToSafeInt(), resultMessage.EnMessage).ToSafeJson();
                logger?.LogWarning($"Res: {result}, StatusCode: {response.HttpStatusCode}");
                response.Body = result;
                CalculateHeaders(response, grTimeDiff, solarTimeDiff);
                break;

            default:
                result = EsbResult.Create(rsCode.ToSafeInt(), resultMessage.EnMessage).ToSafeJson();
                logger?.LogWarning($"Res: {result}, StatusCode: {response.HttpStatusCode}");
                response.Body = result;
                CalculateHeaders(response, DateTime.Now, DateTime.Now);
                break;
        }
    }

    private static void CalculateHeaders(ExceptionHandlerResponse response, DateTime gregorianDateTime, DateTime solarDateTime)
    {
        var headersKeyValues = new Dictionary<string, string>
        {
            {MediatorConst.GregorianDateTimeHeader,gregorianDateTime.ToString(MediatorConst.DateFormat) },
            {MediatorConst.SolarDateTimeHeader,solarDateTime.ToString(MediatorConst.DateFormat)}
        };

        HeadersHelper.AddHeaders(response, headersKeyValues);
    }
}