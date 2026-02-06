using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Models.ResponseModels;

public class ResponseDepositType
{
    [JsonProperty("id")]
    public long? Id { get; set; }

    [JsonProperty("treeRoot")]
    public string TreeRoot { get; set; }

    [JsonProperty("code")]
    public string Code { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("longTermPeriod")]
    public long? LongTermPeriod { get; set; }

    [JsonProperty("countAccount")]
    public long? CountAccount { get; set; }
    
    [JsonProperty("currency")]
    public ResponseCurrency Currency { get; set; }

    [JsonProperty("active")]
    public bool? Active { get; set; }

    [JsonProperty("creationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("changeDate")]
    public long? ChangeDate { get; set; }

    [JsonProperty("sayyahCode")]
    public string SayyahCode { get; set; }
}
