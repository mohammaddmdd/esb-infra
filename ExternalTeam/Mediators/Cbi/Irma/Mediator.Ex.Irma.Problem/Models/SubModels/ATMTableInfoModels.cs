using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.Problem.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<ProblemInputRequest> Problem { get; set; }
    }
}
