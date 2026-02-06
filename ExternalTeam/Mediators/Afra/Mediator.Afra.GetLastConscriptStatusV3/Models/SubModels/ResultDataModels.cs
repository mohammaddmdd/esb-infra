using Newtonsoft.Json;

namespace Mediator.Afra.GetLastConscriptStatusV3.Models.SubModels
{
    public class ResultData
    {
        public string TraceId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Description { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Result { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ErrorCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ErrorMessage { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExpirationDate { get; set; }


        public static ResultData Create(string traceId, Response response = null)
        {
            if (response is null && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                TraceId = traceId,
                Result = response?.Result,
                ErrorCode = response?.ErrorCode,
                Description = response?.Description,
                ErrorMessage = response?.ErrorMessage,
                ExpirationDate =  response?.ExpirationDate ,
            };
        }
    }
}
