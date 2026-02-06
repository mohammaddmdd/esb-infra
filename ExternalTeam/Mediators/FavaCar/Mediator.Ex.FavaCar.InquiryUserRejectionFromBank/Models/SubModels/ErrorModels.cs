using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.FavaCar.InquiryUserRejectionFromBank.Models.SubModels
{
    public class Error
    {
        //[JsonProperty("code")]
        //public long? Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        //[JsonProperty("details")]
        //public string Details { get; set; }

        //[JsonProperty("validationErrors")]
        //public List<ValidationError> ValidationErrors { get; set; }
    }
}
