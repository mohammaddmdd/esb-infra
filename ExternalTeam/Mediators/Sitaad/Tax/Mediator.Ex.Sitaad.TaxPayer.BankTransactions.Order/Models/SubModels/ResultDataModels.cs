using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sitaad.TaxPayer.BankTransactions.Order.Models.SubModels
{
    public class ResultData
    {
        [JsonProperty("TotalCount")]
        public long TotalCount { get; set; }

        [JsonProperty("Report")]
        public List<Detail> Details { get; set; }
    }
}
