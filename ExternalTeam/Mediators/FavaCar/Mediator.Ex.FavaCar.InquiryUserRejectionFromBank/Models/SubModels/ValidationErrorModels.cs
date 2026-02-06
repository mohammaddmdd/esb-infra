using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Models.SubModels
{
    public class ValidationError
    {
        //[JsonProperty("message")]
        //public string Message { get; set; }

        [JsonProperty("members")]
        public List<string> Members { get; set; }
    }
}
