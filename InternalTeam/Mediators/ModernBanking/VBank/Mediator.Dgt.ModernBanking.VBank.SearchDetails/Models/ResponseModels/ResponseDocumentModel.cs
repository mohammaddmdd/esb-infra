using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponseDocument
    {

        [JsonProperty("requirement")]
        public ResponseDocumentRequirement Requirement { get; set; }

        [JsonProperty("value")]
        public ResponseDocumentValue Value { get; set; }


    }
}
