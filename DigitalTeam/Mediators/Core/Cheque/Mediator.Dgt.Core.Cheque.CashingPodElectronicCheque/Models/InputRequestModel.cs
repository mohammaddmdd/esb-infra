using Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Core.Cheque.CashingPodElectronicCheque.Models;

public class InputRequest
{
    /// <summary>
    /// شماره صیاد چک
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string SayadId { get; set; }

    /// <summary>
    /// شبای متعهد(مبدا)
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string FromIban { get; set; }

    /// <summary>
    /// شبای دارنده (مقصد)
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string HolderIban { get; set; }

    /// <summary>
    /// تاریخ سررسید چک مورد نظر
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
    public string CashingDueDate { get; set; }

    /// <summary>
    /// مبلغ چک
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string HolderDeposit { get; set; }

    /// <summary>
    /// سپرده ذینفع(مقصد)
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public decimal CashingAmount { get; set; }

    /// <summary>
    /// اطلاعات ذینفع
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public List<InputHolderCustomer> HolderCustomer { get; set; }

    /// <summary>
    /// اطلاعات ذینفع
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public List<InputCarrierChequeInfo> CarrierChequeInfo { get; set; }

    /// <summary>
    /// وضعیت چک
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    public bool CanBouncedCheque { get; set; }

}