using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.CassetteCassette.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<CassetteCassetteInputRequest> CassetteCassette { get; set; }
    }
}
