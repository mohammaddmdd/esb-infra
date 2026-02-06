using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetIdentificationDocumentTypes.Models.SubModels
{
    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<DataResult> Data { get; set; }

        public string TraceId { get; set; }

        public static ResultData Create(ResultResponse response, string traceId = null)
        {
            if (response is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                Data = (bool)(response?.Data.AnyNotNull()) ? response.Data.Select(DataResult.Create).ToList() : null,
                TraceId = traceId
            };
        }

        public static ResultData CreateUnSuccess(string traceId = null)
        {
            if (string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                TraceId = traceId
            };
        }
    }
}
