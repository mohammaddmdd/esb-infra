

using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models.ResponseModels;

public class ResponseAggregation
{
    [JsonProperty("totalCreditor")]
    public long? TotalCreditor { get; set; }

    [JsonProperty("totalDebtor")]
    public long? TotalDebtor { get; set; }
    
}
