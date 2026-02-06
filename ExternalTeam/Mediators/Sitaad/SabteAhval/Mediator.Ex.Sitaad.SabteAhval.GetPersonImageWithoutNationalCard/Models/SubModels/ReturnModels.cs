using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels
{
    public class Return
    {
        [JsonProperty("image")]
        public string Image { get; set; }

        [JsonProperty("messageList")]
        public List<string> MessageList { get; set; }

        [JsonProperty("errorMessageList")]
        public List<string> ErrorMessageList { get; set; }
    }
}
