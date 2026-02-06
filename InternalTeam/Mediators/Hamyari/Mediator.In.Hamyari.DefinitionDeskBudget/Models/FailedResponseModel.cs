using Newtonsoft.Json;

namespace Mediator.In.Hamyari.DefinitionDeskBudget.Models
{
    public class FailedResponseModel
    {
        [JsonProperty("modelStateErrors")]
        public ModelStateErrors ModelStateErrors { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }

    public class ModelStateErrors
    {
        public string[] ExpireDate { get; set; }
        public string[] ExpireTime { get; set; }
        public string[] Description { get; set; }
        public string[] DeskCode { get; set; }
        public string[] Amount { get; set; }
        public string[] LoanTypeCode { get; set; }
        public string[] BankerCode { get; set; }

    }
}
