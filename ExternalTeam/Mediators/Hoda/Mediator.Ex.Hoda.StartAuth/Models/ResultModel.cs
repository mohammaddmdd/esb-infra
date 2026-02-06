using Mediator.Ex.Hoda.StartAuth.Helpers;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace Mediator.Ex.Hoda.StartAuth.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        public static Result Create(Message message, string wsPassword, HodaResponse response, ILogger logger)
        {
            if (message == null || response == null)
                return null;

            return new Result()
            {
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                ResultData = message.RsCode == 1 ? ResultData.Set(wsPassword, response, logger) : null
            };
        }
    }

    public class ResultData
    {
        public ResultPayload PayLoad { get; set; }
        public string RedirectValue { get; set; }

        public static ResultData Set(string wsPassword, HodaResponse response, ILogger logger)
        {
            if (response == null || response.Payload == null)
                return null;

            return new ResultData()
            {
                PayLoad = ResultPayload.Set(response.Payload),
                RedirectValue = $"hashedData={string.Concat(wsPassword, response.Payload.SpReqId, response.Payload.RefID).ToHashSha3512(logger)}&refId={response.Payload.RefID}"
            };
        }
    }

    public class ResultPayload
    {
        public string RefID { get; set; }
        public string SpReqId { get; set; }

        public static ResultPayload Set(Payload payload)
        {
            if (payload == null)
                return null;

            return new ResultPayload()
            {
                SpReqId = payload.SpReqId,
                RefID = payload.RefID
            };
        }
    }
}
