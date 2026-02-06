using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchLink.Models
{
    public class SuccessResponse
    {
        [JsonProperty("trackingCode")]
        public long? TrackingCode { get; set; }
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }
        [JsonProperty("link")]
        public string Link { get; set; }
    }
}
