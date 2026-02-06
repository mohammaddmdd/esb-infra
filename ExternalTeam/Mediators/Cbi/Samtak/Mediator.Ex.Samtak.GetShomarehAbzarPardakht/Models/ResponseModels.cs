using Newtonsoft.Json;
using Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Models
{
    public class Response
    {
        [JsonProperty("errorList")]
        public List<ErrorWarningDTO> ErrorList { get; set; }

        [JsonProperty("warningList")]
        public List<ErrorWarningDTO> WarningList { get; set; }

        [JsonProperty("returnContent")]
        public string ReturnContent { get; set; }
    }
}
