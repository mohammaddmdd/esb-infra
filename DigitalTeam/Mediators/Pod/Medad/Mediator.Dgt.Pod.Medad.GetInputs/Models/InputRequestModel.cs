using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Medad.GetInputs.Models;

public class InputRequest
{
    /// <summary>
    /// نوع سندشناسه منحصربه‌فرد slug سند قالب
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Slug { get; set; }

}
