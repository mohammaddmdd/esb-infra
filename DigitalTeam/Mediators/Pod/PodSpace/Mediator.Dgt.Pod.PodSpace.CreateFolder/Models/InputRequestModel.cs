using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.PodSpace.CreateFolder.Models;

public class InputRequest
{
    /// <summary>
    /// نام فایل
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Name { get; set; }

    /// <summary>
    /// هش والد
    /// </summary>
    public string ParentHash { get; set; }

    /// <summary>
    /// یکتا باشد
    /// </summary>
    public bool? UniqueName { get; set; }

    /// <summary>
    ///  توکن احراز هویت در پاد
    /// </summary>
    public string Token { get; set; }
}