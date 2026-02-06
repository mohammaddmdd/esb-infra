using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Wallet.AccountStatement.Models.SubModels
{
    public class OutputResponse
    {
        [JsonProperty("recordCount")]
        public int? RecordCount { get; set; }

        [JsonProperty("accountTransInfoList")]
        public List<AccountTransInfoResponse> AccountTransInfoList { get; set; }
    }
}
