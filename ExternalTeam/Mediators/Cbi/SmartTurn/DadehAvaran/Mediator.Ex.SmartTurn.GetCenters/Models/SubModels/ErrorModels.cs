using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.SmartTurn.GetCenters.Models.SubModels
{
    public class Error
    {
        [JsonProperty("pageSize")]
        public List<string> PageSize { get; set; }

        [JsonProperty("pageIndex")]
        public List<string> PageIndex { get; set; }
    }
}
