using Newtonsoft.Json;

namespace Mediator.Proxy.Military.Dispatch.Models.SubModels
{
    public class SuccessPayloadResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("expirationDate", NullValueHandling = NullValueHandling.Ignore)]
        public string ExpirationDate { get; set; }

        public static SuccessPayloadResult Create(ResponseResultData resultData, Dictionary<string, string> resultMapping, string setExpiration = null)
        {
            if (resultData is null)
                return null;
           
            return new SuccessPayloadResult
            {
                Result = resultMapping.TryGetValue(resultData.Result, out var result) ? result : "UNKNOWN",
                Description = resultData.Description,
                ExpirationDate = setExpiration != null && !string.IsNullOrWhiteSpace(resultData.ExpirationDate) ? resultData.ExpirationDate : null
            };
        }


        public static SuccessPayloadResult CreateDgt(DgtResponseResultData resultData, Dictionary<string, string> resultMapping, string setExpiration = null)
        {
            if (resultData is null)
                return null;

            return new SuccessPayloadResult
            {
                Result = resultMapping.TryGetValue(resultData.Result.Result, out var result) ? result : "UNKNOWN",
                Description = resultData.Result.Description,
                ExpirationDate = setExpiration != null && !string.IsNullOrWhiteSpace(resultData.Result.ExpirationDate) ? resultData.Result.ExpirationDate : null
            };
        }
    }

    public class ExceptionPayloadResult
    {
        [JsonProperty("exceptionCode")]
        public string ExceptionCode { get; set; }

        [JsonProperty("exceptionMessage")]
        public string ExceptionMessage { get; set; }

        public static ExceptionPayloadResult Create(string exceptionCode, string exceptionMessage)
        {

            return new ExceptionPayloadResult
            {
                ExceptionCode = exceptionCode,
                ExceptionMessage = exceptionMessage
            };
        }
    }
}
