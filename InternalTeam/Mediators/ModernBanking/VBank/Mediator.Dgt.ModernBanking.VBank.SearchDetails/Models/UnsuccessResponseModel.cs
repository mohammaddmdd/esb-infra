using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models
{
    public class UnsuccessResponse
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("errors")]
        public Dictionary<string, List<string>> Errors { get; set; }
    }
}
