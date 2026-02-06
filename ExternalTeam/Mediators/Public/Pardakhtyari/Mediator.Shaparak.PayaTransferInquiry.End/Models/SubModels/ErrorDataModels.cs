using Newtonsoft.Json;

namespace Mediator.Shaparak.PayaTransferInquiry.End.Models.SubModels
{
    public class ErrorResult
    {
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("extraData")]
        public string ExtraData { get; set; }
        public static ErrorResult Create(int rsCode, string message)
        {
            return new ErrorResult
            {
                ErrorCode = rsCode,
                ErrorDescription = message
            };
        }
    }
}
