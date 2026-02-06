using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Pichak.OwnerChequeStatus.Interfaces;

namespace Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels
{
    public class FailedValidationResponse : IResponse
    {
        [JsonProperty("errorMessage")]
        public Dictionary<string, string> ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }
    }
}
