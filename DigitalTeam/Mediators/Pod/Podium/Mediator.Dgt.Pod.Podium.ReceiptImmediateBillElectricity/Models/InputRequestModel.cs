

using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Podium.ReceiptImmediateBillElectricity.Models;

public class InputRequest
{
    /// <summary>
    /// شناسه قبض
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string BillId { get; set; }

    /// <summary>
    /// شناسه پرداخت
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string PayId { get; set; }

    /// <summary>
    /// درگاه پرداخت
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Channel { get; set; }

    /// <summary>
    /// تاریخ و زمان پرداخت
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd HH:mm:ss)=>1194;NonEmptyString=>3064")]
    public string PaymentDate { get; set; }

    /// <summary>
    /// داده های اضافی (شرح واریز و ....)
    /// </summary>
    public string AdditionalData { get; set; }

    /// <summary>
    /// شماره مرجع تراکنش
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Rrn { get; set; }

}
