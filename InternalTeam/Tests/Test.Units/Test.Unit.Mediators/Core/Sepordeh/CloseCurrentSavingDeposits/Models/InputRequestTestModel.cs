using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Sepordeh.CloseCurrentSavingDeposits.Models
{
   
    public class InputRequestTestModel
    {
        [JsonProperty(Required = Required.Always)]
        public List<string> DepositNumbers { get; set; }
    }
}

