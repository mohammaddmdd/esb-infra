using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Models.ExtraInfoModels
{
    public class ExtraInfo
    {
        [JsonProperty("EXTRA_INFO_KEY")]
        public string ExtraInfoKey { get; set; }

        [JsonProperty("EXTRA_INFO_VALUE")]
        public string ExtraInfoValue { get; set; }
    }
}
