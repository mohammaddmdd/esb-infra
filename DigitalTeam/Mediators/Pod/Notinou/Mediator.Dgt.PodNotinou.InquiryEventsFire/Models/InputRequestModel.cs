using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.InquiryEventsFire.Models;

public class InputRequest
{
    /// <summary>
    /// شناسه درخواست رخداد رویداد
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string RequestId { get; set; }

    /// <summary>
    /// پارامتر صفحه بندی(شماره صفحه)
    /// </summary>
    public int? Offset { get; set; }

    /// <summary>
    /// کاربر فراخوانی کننده سرویس فایر	
    /// </summary>
    public string Username { get; set; }

    /// <summary>
    /// تعداد ردیف های برگشت داده شده در هر صفحه می باشد.
    /// </summary>
    public int? Size { get; set; }

    /// <summary>
    /// شناسه پروفایل اصلی کاربر 
    /// </summary>
    public string PrimaryId { get; set; }

    /// <summary>
    /// نوع پروفایل اصلی کاربر
    /// </summary>
    public string PrimaryIdType { get; set; }

    /// <summary>
    /// نوع اکشن
    /// </summary>
    public string ActionType { get; set; }

    /// <summary>
    /// شناسه پروفایل ثانویه کاربر
    /// </summary>
    public string SecondaryId { get; set; }

    /// <summary>
    /// نوع پروفایل ثانویه
    /// </summary>
    public string SecondaryIdType { get; set; }
}
