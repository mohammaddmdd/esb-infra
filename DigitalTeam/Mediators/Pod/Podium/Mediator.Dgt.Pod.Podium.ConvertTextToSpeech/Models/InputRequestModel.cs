using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Podium.ConvertTextToSpeech.Models;

public class InputRequest
{
    /// <summary>
    /// متن مد نظر
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Text { get; set; }

    /// <summary>
    ///  تیجه پردازش در سرویس
    /// </summary>
    public bool? IsSync { get; set; }

    /// <summary>
    /// هش پوشه پاد اسسیس
    /// </summary>
    public string FolderHash { get; set; }

    /// <summary>
    /// در صورتی فایل تپلود شده یو یک باشد .(فایل های همنام جایگذاری گردد)
    /// </summary>
    public string UniqueName { get; set; }

    /// <summary>
    /// خوانده شدن از کش پاد اسپیس
    /// </summary>
    public bool? CachePolicy { get; set; }

    /// <summary>
    /// عمومی یا خصوصی بودن
    /// </summary>
    public bool? IsPublic { get; set; }

}
