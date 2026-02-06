using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.FinancialPenalty.Models.SubModels
{
    public class Data
    {
        [JsonProperty("ResultValue")]
        public string ResultValue { get; set; }

        //[JsonProperty("ErrorCode")]
        //public string ErrorCode { get; set; }

        //[JsonProperty("ErrorMessage")]
        //public string ErrorMessage { get; set; }

        //[JsonProperty("Exception")]
        //public string Exception { get; set; }

        //[JsonProperty("ExceptionMessage")]
        //public string ExceptionMessage { get; set; }

        //[JsonProperty("ExceptionString")]
        //public string ExceptionString { get; set; }

        //[JsonProperty("ExceptionString")]
        //public string ExeptionResultType { get; set; }
    }
}
