using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.CassetteCassetteInfo.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<CassetteCassetteInfoInputRequest> CassetteCassetteInfo { get; set; }
    }
}
