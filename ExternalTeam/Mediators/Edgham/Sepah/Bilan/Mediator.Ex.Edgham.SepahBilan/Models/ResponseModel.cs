using System.Collections.Generic;
using Newtonsoft.Json;

namespace Mediator.Ex.Edgham.SepahBilan.Models
{
    public class ResponseModel
    {
        [JsonProperty("branchCode")]
        public long BranchCode { get; set; }

        [JsonProperty("dateBilan")]
        public string DateBilan { get; set; }

        [JsonProperty("oprDesc")]
        public string OprDesc { get; set; }

        [JsonProperty("bilans")]
        public List<ResponseBilan> Bilans { get; set; }
    }
}
