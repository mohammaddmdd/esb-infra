using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.SSO.GetListKeys.Models;

public class InputRequest
{
    /// <summary>
    /// کلید
    /// </summary>
    [JsonProperty(Required = Required.Always)]
    [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
    public string KeyId { get; set; }

    /// <summary>
    /// کلید رمزنگاری
    /// </summary>
    public string EncryptKeyId { get; set; }

    /// <summary>
    /// نوع فرمت کلید
    /// </summary>مقادیر قابل قبول در ارسال X-Encrypt-KeyId و keyId با یک دیگر به شرح زیر می باشد:
    public string KeyFormat { get; set; }

}