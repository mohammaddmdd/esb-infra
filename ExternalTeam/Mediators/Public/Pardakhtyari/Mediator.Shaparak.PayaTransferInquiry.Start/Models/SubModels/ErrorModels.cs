using Newtonsoft.Json;

namespace Mediator.Shaparak.PayaTransferInquiry.Start.Models.SubModels
{
    public class ErrorResult
    {
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("extraData")]
        public string ExtraData { get; set; }
        public static ErrorResult Create(int errorCode, string errorDescription, string extraData = null)
        {
            return new ErrorResult
            {
                ErrorCode = errorCode,
                ErrorDescription = errorDescription,
                ExtraData = !string.IsNullOrWhiteSpace(extraData) ? extraData : null
            };
        }

    }
}
