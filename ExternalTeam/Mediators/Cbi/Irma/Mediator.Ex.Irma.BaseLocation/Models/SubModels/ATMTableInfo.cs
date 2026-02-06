using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseLocation.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<BaseLocationInputRequest> BaseLocation { get; set; }
    }
}
