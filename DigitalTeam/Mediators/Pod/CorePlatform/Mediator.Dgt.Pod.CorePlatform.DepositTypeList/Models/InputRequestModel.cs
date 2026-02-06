using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.DepositTypeList.Models;

public class InputRequest
{
    /// <summary>
    /// تعداد آیتم قابل مشاهده
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
    public long Size { get; set; }

    /// <summary>
    /// فاصله از اولین آیتم
    /// </summary>
    public long? Offset { get; set; }

    /// <summary>
    /// شناسه
    /// </summary>
    public long? Id { get; set; }

    /// <summary>
    /// نام نوع سپرده
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// کد نوع سپرده
    /// </summary>
    public string Code { get; set; }

    /// <summary>
    /// نوع سپرده
    /// </summary>
    public string DepositType { get; set; }

    /// <summary>
    /// طول عمر حساب
    /// </summary>
    public long? LongTermPeriod { get; set; }

    /// <summary>
    /// فقره حساب
    /// </summary>
    public long? CountAccount { get; set; }

    /// <summary>
    /// کد ارز
    /// </summary>
    public string CurrencyCode { get; set; }

    /// <summary>
    /// شروع بازه تاریخ
    /// </summary>
    [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
    public string FromDate { get; set; }

    /// <summary>
    /// پایان بازه تاریخ
    /// </summary>
    [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
    public string ToDate { get; set; }

    /// <summary>
    /// کد ارسالی نوع سپرده سمت سیاح
    /// </summary>
    public string SayyahCode { get; set; }
}