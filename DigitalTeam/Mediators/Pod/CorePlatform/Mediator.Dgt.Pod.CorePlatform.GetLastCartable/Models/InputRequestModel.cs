using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.GetLastCartable.Models;

public class InputRequest
{

    /// <summary>
    ///  شناسه کاربر
    /// </summary>
    public string UserId { get; set; }

    /// <summary>
    /// شماره سپرده ی کاربر 
    /// </summary>
    public string DepositNumber { get; set; }

    /// <summary>
    /// کد نوع حساب کارتابل
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string TypeCode { get; set; }

    /// <summary>
    /// از تاریخ
    /// </summary>
    [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
    public string FromDate { get; set; }

    /// <summary>
    /// تا تاریخ
    /// </summary>
    [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
    public string ToDate { get; set; }


}
