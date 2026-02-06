using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetail.Models.ResponseModels
{
    public class ResponseChequeValue
    {

        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("recordVersion")]
        public long? RecordVersion { get; set; }

        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("serial")]
        public string Serial { get; set; }

        [JsonProperty("series")]
        public string Series { get; set; }

        [JsonProperty("assuranceSerial")]
        public string AssuranceSerial { get; set; }
        
        [JsonProperty("status")]
        public long? Status { get; set; }
    }
}
