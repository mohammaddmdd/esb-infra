using Newtonsoft.Json;

namespace Mediator.Ex.FavaCar.GetUserRejecttionAdvocacyList.Models.SubModels
{
    public class ErrorResponse
    {
        //[JsonProperty("code")]
        //public long? Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        //[JsonProperty("details")]
        //public string Details { get; set; }

        //[JsonProperty("validationErrors")]
        //public List<ValidationErrorResponse> ValidationErrors { get; set; }
    }
}
