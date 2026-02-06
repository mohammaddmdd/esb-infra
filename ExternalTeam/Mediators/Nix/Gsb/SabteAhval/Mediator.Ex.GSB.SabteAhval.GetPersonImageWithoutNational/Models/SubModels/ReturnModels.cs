using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models.SubModels
{
    public class Return
    {
        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("errorMessageList")]
        public List<string> ErrorMessageList { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }
    }
}
