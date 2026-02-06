using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.ContractSearch.Models
{
    public class ResponseModel
    {
        [JsonProperty("isSuccess")]
        public string IsSuccess { get; set; }
        [JsonProperty("rsCode")]
        public string RsCode { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("errors")]
        public List<string> Errors { get; set; }
        [JsonProperty("data")]
        public List<Data> Data { get; set; }
    }
    public class Data
    {
        [JsonProperty("subject")]
        public string Subject { get; set; }
        [JsonProperty("contractType")]
        public string ContractType { get; set; }
        [JsonProperty("contractNumber")]
        public string ContractNumber { get; set; }
        [JsonProperty("cRPContractNumber")]
        public string CRPContractNumber { get; set; }
        [JsonProperty("beginDate")]
        public string BeginDate { get; set; }
        [JsonProperty("endDate")]
        public string EndDate { get; set; }
        [JsonProperty("currencyType")]
        public string CurrencyType { get; set; }
        [JsonProperty("currencyId")]
        public string CurrencyId { get; set; }
        [JsonProperty("amount")]
        public string Amount { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
    }
}