using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.ConfSFConfiguration.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<ConfSFConfigurationInputRequest> ConfSFConfiguration { get; set; }
    }
}
