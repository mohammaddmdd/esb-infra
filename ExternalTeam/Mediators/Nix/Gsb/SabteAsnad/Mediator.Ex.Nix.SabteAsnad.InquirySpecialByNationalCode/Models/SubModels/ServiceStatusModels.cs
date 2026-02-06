using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels
{
    public class ServiceStatus
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public List<string> Status { get; set; }
    }
}
