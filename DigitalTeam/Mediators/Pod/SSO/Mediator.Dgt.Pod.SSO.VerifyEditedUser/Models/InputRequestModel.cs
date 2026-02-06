using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.VerifyEditedUser.Models;

public class InputRequest
{
    /// <summary>
    /// شماره همراه جدید
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Verifiable { get; set; }

    /// <summary>
    /// کد
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string Code { get; set; }

    /// <summary>
    /// هویت
    /// </summary>
    public string Identity { get; set; }

    /// <summary>
    /// نوع هویت
    /// </summary>
    public string IdentityType { get; set; }
}
