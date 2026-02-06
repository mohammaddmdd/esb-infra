using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sitaad.Tax.EconomicNumberInquiry.Models;

public class InputRequest
{
    /// <summary>
    /// شماره اقتصادی
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
    public string EconomicNo { get; set; }

    /// <summary>
    /// کد/شناسه ملی
    /// </summary>
    public string NationalId { get; set; }
}
