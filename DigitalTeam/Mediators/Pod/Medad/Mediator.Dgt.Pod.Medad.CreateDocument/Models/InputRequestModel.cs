using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Medad.CreateDocument.Models;

internal class InputRequest
{
    /// <summary>
    /// نام سفارشی قالب استفاده‌شده
    /// </summary>
    public string TemplateName { get; set; }

    /// <summary>
    /// مقادیر متغیرهای قالب
    /// </summary>
    public Dictionary<string, object> Fields { get; set; }

    /// <summary>
    /// اسلاگ دسته‌بندی برای سند جدید
    /// </summary>
    public string CategorySlug { get; set; }

    /// <summary>
    /// عنوان سند جدید
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Title { get; set; }

    /// <summary>
    /// نوع سند
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Type { get; set; }

    /// <summary>
    /// توضیح سند جدید
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// شناسه یکتا برای سند قالب
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Slug { get; set; }

    /// <summary>
    /// شناسه یکتای سند	
    /// </summary>
    public string CustomId { get; set; }

}
