using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Switch.GetTrxMonitoringInformation.Models
{
    public class ResponseModel
    {
        [JsonProperty("responseCode")]
        public string ResponseCode { get; set; }

        [JsonProperty("data")]
        public List<DataModel> Data { get; set; }

        public class DataModel
        {
            [JsonProperty("id")]
            public string Id { get; set; }

            [JsonProperty("destbankid")]
            public string DestinationBank { get; set; }

            [JsonProperty("auth_amt")]
            public string Amount { get; set; }

            [JsonProperty("apppan")]
            public string CardNumber { get; set; }

            [JsonProperty("rscode")]
            public string RsCode { get; set; }

            [JsonProperty("terminal")]
            public string Terminal { get; set; }

            [JsonProperty("received_dt")]
            public string ReceivedDate { get; set; }

            [JsonProperty("ifx_type")]
            public string TransactionType { get; set; }

            [JsonProperty("branchcode")]
            public string BranchCode { get; set; }

            [JsonProperty("recvbankid")]
            public string RecVBankId { get; set; }

            [JsonProperty("thirdpartycode00")]
            public string ThirdPartyCode { get; set; }

            [JsonProperty("isfully_reversed")]
            public string IsFullyReversed { get; set; }

            [JsonProperty("life_cycle")]
            public string LifeCycle { get; set; }

            [JsonProperty("trnseqcntr")]
            public string IssueTracking { get; set; }
        }
    }
}
