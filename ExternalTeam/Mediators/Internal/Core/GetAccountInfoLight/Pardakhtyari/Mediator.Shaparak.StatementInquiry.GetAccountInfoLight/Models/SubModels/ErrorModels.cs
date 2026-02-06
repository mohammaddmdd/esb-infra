
using Newtonsoft.Json;

namespace Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Models.SubModels
{
    public class Error
    {
        [JsonProperty("errorCode")]
        public int ErrorCode { get; set; }

        [JsonProperty("errorDescription")]
        public string ErrorDescription { get; set; }

        [JsonProperty("extraData")]
        public string ExtraData { get; set; }

        public static Error Set(int errorCode, string errorDescription, string extraData)
        {
            return new Error
            {
                ErrorCode = errorCode,
                ErrorDescription = errorDescription,
                ExtraData = !string.IsNullOrWhiteSpace(extraData) ? extraData : null
            };
        }
    }
}
