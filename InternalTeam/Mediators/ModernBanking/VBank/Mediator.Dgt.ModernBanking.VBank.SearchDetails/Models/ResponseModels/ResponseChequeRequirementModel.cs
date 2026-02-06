using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponseChequeRequirement
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount{ get; set; }

        [JsonProperty("chequeDate")]
        public string ChequeDate { get; set; }

        [JsonProperty("receiverName")]
        public string ReceiverName { get; set; }

    }
}
