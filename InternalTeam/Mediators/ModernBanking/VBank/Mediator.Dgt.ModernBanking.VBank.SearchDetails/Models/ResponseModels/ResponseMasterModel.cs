using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponseMaster
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

    }
}
