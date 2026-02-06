using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.ModernBanking.AddAgents.Models
{
    public class InputRequestTestModel
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> AgentNationalCodes { get; set; }
    }
}
