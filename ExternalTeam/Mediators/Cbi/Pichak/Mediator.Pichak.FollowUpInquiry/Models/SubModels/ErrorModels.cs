using Newtonsoft.Json;

namespace Mediator.Pichak.FollowUpInquiry.Models.SubModels
{
    public class Error
    {
        [JsonProperty("errorCode")]
        public  string ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        public static Error Set(string errorCode, string errorMessage)
        {
            if (errorCode == null || errorMessage == null)
                return null;

            return new Error
            {
                ErrorCode = errorCode,
                ErrorMessage = errorMessage,
            };
        }
    }
}
