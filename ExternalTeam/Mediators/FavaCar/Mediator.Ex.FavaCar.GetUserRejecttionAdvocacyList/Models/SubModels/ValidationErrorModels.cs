using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models.SubModels
{
    public class ValidationErrorResponse
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("members")]
        public List<string> Members { get; set; }
    }
}
