using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels
{
    public class ResponseInnerResultQuotes
    {
        [JsonProperty("quotes")]
        public List<ResponseInnerResultProvider> Quotes { get; set; }
    }

}
