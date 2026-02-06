

using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetAccountBill.Models.ResponseModels;

public class ResponseCurrency
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("code")]
    public string Code { get; set; }
}
