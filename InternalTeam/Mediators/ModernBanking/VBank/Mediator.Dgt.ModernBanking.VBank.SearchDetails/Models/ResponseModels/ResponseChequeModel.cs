using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponseCheque
    {
        [JsonProperty("requirement")]
        public ResponseChequeRequirement Requirement { get; set; }

        [JsonProperty("value")]
        public ResponseChequeValue Value { get; set; }


    }
}
