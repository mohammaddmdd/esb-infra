using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models;

public class InputRequest
{
    /// <summary>
    /// توکن احراز هویت
    /// </summary>
    public string Token { get; set; }

    /// <summary>
    ///   هش فایل/پوشه برای اشتراک‌گذاری
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Hash { get; set; }

    /// <summary>
    ///  شناسه‌ی کاربر
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Identity { get; set; }

    /// <summary>
    ///   تاریخ انقضای اشتراک‌گذاری
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd HH:mm:ss)=>1194")] 
    public string Expiration { get; set; }

    /// <summary>
    ///  دسترسی‌های مد نظر برای اعطا به کاربر
    /// </summary>
    public List<string> Access { get; set; }

    /// <summary>
    ///  نوع شناسه ورودی
    /// </summary>
    public string IdentityType { get; set; }



}