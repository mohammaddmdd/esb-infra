using Newtonsoft.Json;

namespace Mediator.Ex.IranianRanking.GetLastStatusOfPersonCheque.Models.SubModels
{
    public class ResponseData
    {
        [JsonProperty("personChequeItems")]
        public List<PersonChequeItem> PersonChequeItems { get; set; }

        [JsonProperty("SumTotalAmount")]
        public long? SumTotalAmount { get; set; }

        [JsonProperty("sumCount")]
        public long? SumCount { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }
    }

    public class PersonChequeItem
    {
        [JsonProperty("checkStatusTitle")]
        public string CheckStatusTitle { get; set; }
        
        [JsonProperty("checkStatusId")]
        public long? CheckStatusId { get; set; }
        
        [JsonProperty("totalAmount")]
        public long? TotalAmount { get; set; }
        
        [JsonProperty("count")]
        public long? Count { get; set; }
    }
}
