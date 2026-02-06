using Newtonsoft.Json;
using Mediator.Pichak.OwnerChequeStatus.Interfaces;

namespace Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels
{
    public class FailedResponse : IResponse
    {
        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }
}
